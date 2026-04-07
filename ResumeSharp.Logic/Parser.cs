using Python.Runtime;
using System.Linq;
using ResumeSharp.Shared.Models;

namespace ResumeSharp.Logic
{
    /// <summary>
    /// Class <c>Parser</c> encapsulates the functionality of the python parsing scripts.
    /// To call a parser function:
    /// <example>
    /// <code>
    /// Parser parser = new Parser();
    /// parser.ExtractResumeTextFromFile("path");
    /// </code>
    /// </example>
    /// </summary>
    public class Parser
    {
        private string pythonPath { get; set; }
        private bool isInitialized { get; set; }
        private string pythonScript { get; set; }

        public Parser()
        {
            pythonPath = $"C:\\Users\\{Environment.UserName}\\AppData\\Local\\Python\\pythoncore-3.11-64\\python311.dll";
            Runtime.PythonDLL = pythonPath;
            try
            {
                PythonEngine.Initialize();
                isInitialized = true;
                pythonScript = "parser";
            }
            catch (Exception ex) { Console.WriteLine($"Failed to start parser. ({ex.Message})"); }
        }

        public string ExtractResumeFile(string path)
        {
            string extracted = "";
            using (Py.GIL())
            {
                dynamic script = Py.Import(pythonScript);
                extracted = script.extract_resume_file(path);
            }
            return extracted;
        }

        public string TextPreprocess(string text)
        {
            string processed = "";
            using (Py.GIL())
            {
                dynamic script = Py.Import(pythonScript);
                processed = script.text_preprocessing(text);
            }
            return processed;
        }

        public string TextNormalize(string text)
        {
            string normalized = "";
            using (Py.GIL())
            {
                dynamic script = Py.Import(pythonScript);
                normalized = script.text_normalizer(text);
            }
            return normalized;
        }

        public Dictionary<string, List<string>> ParseSections(string text, string headers)
        {
            Dictionary<string, List<string>> sections = new Dictionary<string, List<string>>();
            using (Py.GIL())
            {
                dynamic script = Py.Import(pythonScript);
                dynamic rawSections = script.parse_sections(text, headers).items();
                foreach (var sect in rawSections)
                {
                    sections[sect[0].ToString()] = ((string[])sect[1]).ToList<string>();
                }
            }
            return sections;
        }

        public List<string> ExtractSkills(List<string> section)
        {
            List<string> skills = new List<string>();
            using (Py.GIL())
            {
                dynamic script = Py.Import(pythonScript);
                skills = ((string[])script.extract_skills(section)).ToList<string>();
            }
            return skills;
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
                sections = ParseSections(extracted, "header_dictionary.json");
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
