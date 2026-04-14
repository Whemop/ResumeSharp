// ============================================================
// ResumeParserService.cs
// Project: ResumeSharp.Logic
//
// Purpose:
// Thin service wrapper around the Parser class that exposes
// the resume parsing pipeline to the rest of the application.
// Keeps the controller clean by isolating the Parser dependency.
//
// Registered as: Singleton in Program.cs
//
// Why Singleton:
// Python.NET can only be initialized once per process lifetime.
// If this were Scoped or Transient, a new Parser instance would
// be created per request, causing Python.NET to throw on the
// second initialization attempt. Singleton ensures Parser is
// created exactly once and reused for all requests.
//
// ============================================================

using ResumeSharp.Logic;

namespace ResumeSharp.Logic.Services
{
    public class ResumeParserService
    {
        // Parser is created once at startup and reused for all requests.
        // Nullable because Parser initialization can fail if Python is not found.
        private readonly Parser? _parser;

        public ResumeParserService()
        {
            // Parser initialization happens here — this is where Python.NET
            // loads the DLL and initializes the Python engine and ML models.
            // This can take several minutes on first run.
            _parser = new Parser();
        }

        public bool IsReady => _parser?.isInitialized ?? false;

        /// <summary>
        /// Runs the full resume parsing pipeline on the file at the given path
        /// and returns a list of extracted skill strings.
        /// Returns an empty list if the parser failed to initialize or if
        /// no skills section was found in the resume.
        /// </summary>
        /// <param name="filePath">Absolute path to the resume file on disk</param>
        public List<string> GetSkillsFromPath(string filePath)
        {
            if (_parser == null) return new List<string>();
            return _parser.GetSkillsFromFile(filePath);
        }
    }
}