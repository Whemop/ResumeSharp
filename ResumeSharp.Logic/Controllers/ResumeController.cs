// ============================================================
// ResumeController.cs
// Project: ResumeSharp.Logic
//
// Purpose:
// REST API controller that handles resume file uploads and
// routes them through the Python parsing pipeline. Accepts a
// file from the Blazor client, saves it temporarily to disk
// so the Python parser can read it by file path, runs the
// full parsing pipeline, and returns a list of extracted skills.
//
// Base Route: api/resume
//
// Endpoints:
// - POST api/resume/parse → Upload and parse a resume file
//
// Dependencies:
// - ResumeParserService: Singleton service wrapping the Python
//   parser. Registered as Singleton in Program.cs because
//   Python.NET can only be initialized once per process.
//
// Notes:
// - File is saved to a system temp directory before parsing
//   because the Python script requires a file path on disk,
//   not a stream. The temp file is always cleaned up after.
// - A 500ms delay before deletion gives Python time to fully
//   release the file handle before we attempt to delete it.
// - File size is limited to 10MB, configured in Program.cs
//   via FormOptions.MultipartBodyLengthLimit.
// - Supported file types: PDF, DOCX, DOC, TXT
//
// TODO (DB Integration):
// Once the DB is implemented, this endpoint should be updated
// to also save the parsed skills to the DB tied to a resume
// record. The likely flow would be:
// 1. Save the resume metadata (filename, upload date, user ID)
//    to the DB to get a resume record ID
// 2. Save the extracted skills to the DB tied to that record ID
// 3. Return the skills list to the client as normal
// The client (Qualifications.razor) can then load skills from
// the DB on subsequent visits rather than re-parsing every time.
// ============================================================

using Microsoft.AspNetCore.Mvc;
using ResumeSharp.Logic.Services;

namespace ResumeSharp.Logic.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ResumeController : ControllerBase
    {
        private readonly ResumeParserService _parserService;

        public ResumeController(ResumeParserService parserService)
        {
            _parserService = parserService;
        }

        /// <summary>
        /// GET api/resume/status
        /// Returns whether the Python parser has finished initializing
        /// and is ready to accept file uploads. The Blazor client polls
        /// this endpoint on page load and blocks interaction until ready.
        /// </summary>
        [HttpGet("status")]
        public ActionResult<object> GetParserStatus()
        {
            return Ok(new { isReady = _parserService.IsReady });
        }

        /// <summary>
        /// POST api/resume/parse
        /// Accepts a resume file upload, saves it to a temp path,
        /// runs the Python parsing pipeline, and returns the list
        /// of extracted skill strings. Returns 400 for invalid input
        /// and 500 if an error occurs during parsing.
        /// </summary>
        [HttpPost("parse")]
        public async Task<ActionResult<List<string>>> Parse(IFormFile file)
        {
            // Validate file is present and not empty
            if (file == null || file.Length == 0)
                return BadRequest("No file provided.");

            // Validate file extension before passing to Python
            var allowedExtensions = new[] { ".pdf", ".docx", ".doc", ".txt" };
            var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
            if (!allowedExtensions.Contains(ext))
                return BadRequest($"Unsupported file type. Allowed types: {string.Join(", ", allowedExtensions)}");

            var tempPath = Path.Combine(Path.GetTempPath(), $"{Guid.NewGuid()}{ext}");

            try
            {
                // Write the uploaded file to disk with a closed stream before Python reads it.
                // The using block ensures the stream is fully disposed before parsing begins,
                // preventing file lock conflicts between .NET and Python.
                using (var stream = new FileStream(tempPath, FileMode.Create))
                {
                    await file.CopyToAsync(stream);
                }

                // Run the full Python parsing pipeline — extract text, parse sections, extract skills
                // TODO: Once DB is ready, also save skills here tied to a resume record
                var skills = _parserService.GetSkillsFromPath(tempPath);
                return Ok(skills);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Parse endpoint error: {ex.Message}");
                return StatusCode(500, "An error occurred during parsing.");
            }
            finally
            {
                // Always attempt to clean up the temp file.
                // The 500ms delay gives Python time to fully release its file handle
                // before we attempt deletion. If deletion still fails, the OS will
                // clean up the temp directory automatically.
                await Task.Delay(500);
                if (System.IO.File.Exists(tempPath))
                {
                    try { System.IO.File.Delete(tempPath); }
                    catch { Console.WriteLine("Could not delete temp file — will be cleaned up by OS later."); }
                }
            }
        }
    }
}
