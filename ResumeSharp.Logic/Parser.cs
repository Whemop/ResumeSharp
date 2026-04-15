// ============================================================
// Parser.cs
// Project: ResumeSharp.Logic
//
// Purpose:
// C# wrapper around the Python resume parsing script (parser.py).
// Uses Python.NET to initialize a Python runtime within the
// .NET process and call Python functions directly from C#.
//
// Parsing Pipeline:
// 1. ExtractResumeFile   — reads text from PDF/DOCX/DOC/TXT
// 2. ParseSections       — splits text into labeled sections
//                          (skills, experience, education, etc.)
//                          using header_dictionary.json for matching
// 3. ExtractSkills       — runs spaCy NLP on the skills section
//                          to extract noun chunks as skill strings
//
// The main entry point for the full pipeline is GetSkillsFromFile.
//
// Python Dependencies (install via requirements.txt):
// - spaCy with en_core_web_trf model
// - sentence-transformers (all-MiniLM-L6-v2)
// - pdfplumber, python-docx, spire (for file extraction)
//
// Required Files (must be set to Copy to Output Directory):
// - parser.py            — the Python parsing script
// - header_dictionary.json — section header lookup table
//
// Python Version Compatibility:
// Python.NET works best with Python 3.10 or 3.11.
// The FindPythonDll method prefers 3.11 but will fall back
// to other versions if needed. Python 3.13 is not recommended.
//
// GIL (Global Interpreter Lock) Notes:
// PythonEngine.Initialize() acquires the GIL on the calling thread.
// BeginAllowThreads() is called after initialization to release it
// so subsequent requests on other threads can acquire it via Py.GIL().
// Without this, all Python calls after initialization will deadlock.
//
// ============================================================


using Python.Runtime;
using System.Linq;
using ResumeSharp.Shared.Models;

namespace ResumeSharp.Logic
{
    public class Parser
    {
        private string pythonPath { get; set; }
        public bool isInitialized { get; set; }
        private string pythonScript { get; set; }

        public Parser()
        {
            pythonPath = FindPythonDll();

            if (string.IsNullOrEmpty(pythonPath))
            {
                Console.WriteLine("Failed to start parser: Could not find Python DLL.");
                isInitialized = false;
                return;
            }

            Console.WriteLine($"Setting Python DLL to: {pythonPath}");
            Runtime.PythonDLL = pythonPath;
            // Set the script name before the try block so it's available inside
            pythonScript = "parser"; 

            try
            {
                Console.WriteLine("Initializing Python engine...");
                PythonEngine.Initialize();
                Console.WriteLine("Python engine initialized successfully.");

                using (Py.GIL())
                {
                    Console.WriteLine("Importing sys module...");
                    dynamic sys = Py.Import("sys");
                    // Add the build output directory to Python's module search path
                    // so it can find parser.py which is copied there on build
                    string outputDir = AppDomain.CurrentDomain.BaseDirectory;
                    sys.path.append(outputDir);
                    Console.WriteLine($"Added to Python path: {outputDir}");

                    // Import the parser script — this triggers the ML model loading
                    // (spaCy en_core_web_trf and SentenceTransformer all-MiniLM-L6-v2)
                    // which is the slow part on first run
                    Console.WriteLine("Loading spaCy and sentence transformer models...");
                    dynamic script = Py.Import(pythonScript);
                    Console.WriteLine("Models loaded successfully.");
                }

                // Release the GIL after initialization so subsequent requests on
                // other threads can acquire it via Py.GIL() without deadlocking
                PythonEngine.BeginAllowThreads();
                isInitialized = true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Failed to start parser: {ex.Message}");
                Console.WriteLine($"Inner exception: {ex.InnerException?.Message}");
                Console.WriteLine($"Stack trace: {ex.StackTrace}");
                isInitialized = false;
            }
        }

        /// <summary>
        /// Searches common Python installation paths for a compatible Python DLL.
        /// Checks the standard Programs\Python directory for any Python 3.x install.
        /// </summary>
        private string FindPythonDll()
        {
            bool pythonInstallManagerInstall = false; // Flag for if python was installed from the Python Install Manager
            string localAppData = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
            string pythonBaseDir = Path.Combine(localAppData, "Programs", "Python");

            if (!Directory.Exists(pythonBaseDir))
            {
                Console.WriteLine($"Python installation directory not found at: {pythonBaseDir}");

                // If python isn't found in the Programs folder, try searching in %APPDATA% directly
                // for a PIM install.
                pythonInstallManagerInstall = true;
                pythonBaseDir = Path.Combine(localAppData, "Python");
                if (!Directory.Exists(pythonBaseDir))
                {
                    Console.WriteLine($"Python installation directory not found at: {pythonBaseDir}");
                    return string.Empty;
                }
            }

            // Preferred versions in order - 3.11 first for Python.NET compatibility
            var preferredVersions = (pythonInstallManagerInstall) ?
                new[] { "pythoncore-3.11-64", "pythoncore-3.10-64", "pythoncore-3.12-64", "pythoncore-3.13-64" } : 
                new[] { "Python311", "Python310", "Python312", "Python313" };

            foreach (var version in preferredVersions)
            {
                var versionDir = Path.Combine(pythonBaseDir, version);
                if (!Directory.Exists(versionDir)) continue;

                var dlls = Directory.GetFiles(versionDir, "python3*.dll")
                    .Where(f => !Path.GetFileName(f).Equals("python3.dll", StringComparison.OrdinalIgnoreCase))
                    .ToList();

                if (dlls.Any())
                {
                    Console.WriteLine($"Found Python DLL: {dlls[0]}");
                    return dlls[0];
                }
            }

            Console.WriteLine("No compatible Python DLL found.");
            return string.Empty;
        }

        /// <summary>
        /// Extracts raw text from a resume file.
        /// Supports PDF, DOCX, DOC, and TXT formats.
        /// Calls parser.py's extract_resume_file function.
        /// </summary>
        public string ExtractResumeFile(string path)
        {
            if (!isInitialized) return string.Empty;
            string extracted = "";
            using (Py.GIL())
            {
                dynamic script = Py.Import(pythonScript);
                extracted = script.extract_resume_file(path);
            }
            return extracted;
        }

        /// <summary>
        /// Cleans and preprocesses extracted resume text.
        /// Removes bullet markers, normalizes whitespace, and
        /// joins continuation lines. Calls parser.py's text_preprocessing.
        /// </summary>
        public string TextPreprocess(string text)
        {
            if (!isInitialized) return string.Empty;
            string processed = "";
            using (Py.GIL())
            {
                dynamic script = Py.Import(pythonScript);
                processed = script.text_preprocessing(text);
            }
            return processed;
        }

        /// <summary>
        /// Normalizes a single line of text to lowercase with
        /// cleaned whitespace and markers. Calls parser.py's text_normalizer.
        /// </summary>
        public string TextNormalize(string text)
        {
            if (!isInitialized) return string.Empty;
            string normalized = "";
            using (Py.GIL())
            {
                dynamic script = Py.Import(pythonScript);
                normalized = script.text_normalizer(text);
            }
            return normalized;
        }

        /// <summary>
        /// Splits resume text into labeled sections (skills, experience,
        /// education, etc.) using header_dictionary.json for exact and
        /// semantic header matching. Returns a dictionary keyed by section name.
        /// Calls parser.py's parse_sections function.
        /// </summary>
        public Dictionary<string, List<string>> ParseSections(string text)
        {
            if (!isInitialized) return new Dictionary<string, List<string>>();
            Dictionary<string, List<string>> sections = new Dictionary<string, List<string>>();

            // Build absolute path to header_dictionary.json in the build output directory
            // This file must be set to "Copy to Output Directory" in Visual Studio
            string headerPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "header_dictionary.json");

            using (Py.GIL())
            {
                dynamic script = Py.Import(pythonScript);
                dynamic rawSections = script.parse_sections(text, headerPath).items();
                foreach (var sect in rawSections)
                {
                    sections[sect[0].ToString()] = ((string[])sect[1]).ToList<string>();
                }
            }
            return sections;
        }

        /// <summary>
        /// Runs spaCy NLP on the skills section text to extract
        /// noun chunks as individual skill strings.
        /// Calls parser.py's extract_skills function.
        /// </summary>
        public List<string> ExtractSkills(List<string> section)
        {
            if (!isInitialized) return new List<string>();
            List<string> skills = new List<string>();
            using (Py.GIL())
            {
                dynamic script = Py.Import(pythonScript);
                skills = ((string[])script.extract_skills(section)).ToList<string>();
            }
            return skills;
        }

        /// <summary>
        /// Runs the full parsing pipeline on a resume file and returns
        /// the extracted skills list. This is the primary method called
        /// by ResumeParserService and ultimately by the API endpoint.
        /// Returns an empty list if initialization failed or no skills
        /// section was found.
        /// </summary>
        public List<string> GetSkillsFromFile(string filePath)
        {
            if (!isInitialized) return new List<string>();
            try
            {
                Console.WriteLine($"Starting extraction for: {filePath}");
                string extracted = ExtractResumeFile(filePath);
                Console.WriteLine($"Extraction complete. Text length: {extracted.Length}");

                Console.WriteLine("Starting section parsing...");
                var sections = ParseSections(extracted);
                Console.WriteLine($"Section parsing complete. Sections found: {string.Join(", ", sections.Keys)}");

                if (!sections.ContainsKey("skills") || !sections["skills"].Any())
                {
                    Console.WriteLine("No skills section found in resume.");
                    return new List<string>();
                }

                Console.WriteLine($"Starting skill extraction. Skills section has {sections["skills"].Count} lines.");
                var skills = ExtractSkills(sections["skills"]);
                Console.WriteLine($"Skill extraction complete. Found {skills.Count} skills.");

                return skills;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error extracting skills: {ex.Message}");
                Console.WriteLine($"Stack trace: {ex.StackTrace}");
                return new List<string>();
            }
        }


        /// <summary>
        /// Debug function for testing all parser functions.
        /// </summary>
        public void TestParser(string pathToResume)
        {
            string extracted = "";
            string processed = "";
            Dictionary<string, List<string>> sections = new Dictionary<string, List<string>>();
            List<string> skills = new List<string>();

            try
            {
                extracted = ExtractResumeFile(pathToResume);
                processed = TextPreprocess(extracted);
                sections = ParseSections(extracted);
                skills = ExtractSkills(sections["skills"]);
            }
            catch (Exception e) { Console.WriteLine(e); }
            finally
            {
                Console.WriteLine($"Results:\nExtracted: {extracted}\nProcessed: {processed}\nSections: {sections.Keys.ToString()}\nSkills: {skills}");
            }
        }
    }
}
