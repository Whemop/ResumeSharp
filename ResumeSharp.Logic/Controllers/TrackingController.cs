// ============================================================
// TrackingController.cs
// Project: ResumeSharp.Logic
//
// Purpose:
// REST API controller that handles all job tracking operations.
// Provides endpoints for saving, retrieving, updating, and
// removing tracked job applications.
//
// Base Route: api/tracking
//
// Endpoints:
// - POST   api/tracking         → Track a new job
// - GET    api/tracking         → Get all tracked applications
// - PUT    api/tracking         → Update an existing application
// - DELETE api/tracking/{id}   → Remove a tracked application
// ============================================================

using Microsoft.AspNetCore.Mvc;
using ResumeSharp.Shared.Models;

namespace ResumeSharp.Logic.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TrackingController : ControllerBase
    {
        private readonly Database _db;

        public TrackingController()
        {
            _db = new Database();
        }

        /// <summary>
        /// POST api/tracking
        /// Saves a job to the Jobs table and creates an Application record
        /// linking it to a default resume. Returns the new Application ID.
        /// </summary>
        [HttpPost]
        public ActionResult<int> TrackJob([FromBody] Job job)
        {
            if (job == null)
                return BadRequest("No job provided.");

            try
            {
                job.Id = null;

                // InsertUpdateJob now returns the new JobID directly on INSERT
                int jobId = _db.InsertUpdateJob(job);

                var application = new Application
                {
                    Job = new Job { Id = jobId },
                    Resume = new Resume { Id = 1 }, // TODO: Replace with active resume IDs
                    Date = DateTime.Now.ToString("yyyy-MM-dd"),
                    Status = "Saved",
                    Notes = null
                };

                _db.InsertUpdateApplication(application);
                int applicationId = _db.GetLastInsertedID();

                return Ok(applicationId);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"TrackJob error: {ex.Message}");
                Console.WriteLine($"Stack trace: {ex.StackTrace}");
                return StatusCode(500, $"An error occurred: {ex.Message}");
            }
        }

        /// <summary>
        /// GET api/tracking
        /// Returns all tracked applications with their associated job details.
        /// </summary>
        [HttpGet]
        public ActionResult<List<Application>> GetTrackedJobs()
        {
            try
            {
                var applications = _db.GetApplications();
                return Ok(applications);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"GetTrackedJobs error: {ex.Message}");
                return StatusCode(500, "An error occured while loading tracked jobs.");
            }
        }

        /// <summary>
        /// PUT api/tracking
        /// Updates an existing application's status, notes, and job details.
        /// </summary>
        [HttpPut]
        public ActionResult UpdateApplication([FromBody] Application application)
        {
            if (application == null || application.Id == null)
                return BadRequest("Invalid application data.");

            try
            {
                // Update job details
                _db.InsertUpdateJob(application.Job);

                // Ensure Resume is not null before updating application
                if (application.Resume == null)
                    application.Resume = new Resume { Id = 1 }; // TODO: Replace with active resume ID

                _db.InsertUpdateApplication(application);
                return Ok();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Update Application error: {ex.Message}");
                Console.WriteLine($"Stack trace: {ex.StackTrace}");
                return StatusCode(500, "An error occurred while updating the application.");
            }
        }

        /// <summary>
        /// DELETE api/tracking/{id}
        /// Removes a tracked application by its ApplicationID.
        /// </summary>
        [HttpDelete("{id}")]
        public ActionResult DeleteApplication(int id)
        {
            try
            {
                _db.DeleteApplicationByID(id);
                return Ok();
            }
            catch(Exception ex)
            {
                Console.WriteLine($"DeleteApplication error: {ex.Message}");
                return StatusCode(500, "An error occured while deleting the application.");
            }
        }
    }
}
