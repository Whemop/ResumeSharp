using System.Data.SQLite;
using ResumeSharp.Shared.Models;

public class Database
{
    public string dbName = "db_resumesharp";  // Default database to connect to
    #pragma warning disable IDE0044 // Ignore Add readonly modifier warning
    private string connectionString;
    #pragma warning restore IDE0044 // Undo Ignore ^
    SQLiteConnection connection;

    public Database()
    {
        string dbDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Database");
        connectionString = $"Data Source={Path.Combine(dbDir, dbName)}.db;Version=3;";
        Console.WriteLine($"Database path: {Path.Combine(dbDir, dbName)}.db");
        connection = new SQLiteConnection(connectionString);
    }

    public Database(string databaseName)
    {
        dbName = databaseName;
        string dbDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Database");
        connectionString = $"Data Source={Path.Combine(dbDir, dbName)}.db;Version=3;";
        Console.WriteLine($"Database path: {Path.Combine(dbDir, dbName)}.db");
        connection = new SQLiteConnection(connectionString);
    }

    public bool InitializeDatabaseTables()
    {
        try
        {
            connection.Open();

            string createResumes = """
                CREATE TABLE IF NOT EXISTS "Resumes" (
                    "ResumeID"    INTEGER NOT NULL UNIQUE,
                    "Name"        TEXT,
                    "Address"     TEXT,
                    "Email"       TEXT,
                    "PhoneNumber" TEXT,
                    "Skills"      TEXT,
                    "Projects"    TEXT,
                    "Awards"      TEXT,
                    "Experiences" TEXT,
                    "IsDefault"   INTEGER NOT NULL DEFAULT 0,
                    PRIMARY KEY("ResumeID" AUTOINCREMENT)
                )
                """;
            string createJobs = $"""
                CREATE TABLE IF NOT EXISTS "Jobs" (
                	"JobID"	INTEGER NOT NULL UNIQUE,
                	"Title"	TEXT NOT NULL,
                	"Company"	TEXT NOT NULL,
                	"Location"	TEXT NOT NULL,
                	"Description"	TEXT NOT NULL,
                	"Link"	TEXT NOT NULL,
                	"PostedDate"	TEXT NOT NULL,
                	"EmploymentType"	TEXT,
                	"Salary"	TEXT,
                	"Source"	TEXT,
                	PRIMARY KEY("JobID" AUTOINCREMENT)
                )
                """;
            string createApplications = $"""
                CREATE TABLE IF NOT EXISTS "Applications" (
                    "ApplicationID" INTEGER NOT NULL UNIQUE,
                    "ResumeID"      INTEGER,
                    "Date"          TEXT NOT NULL,
                    "Status"        TEXT NOT NULL DEFAULT 'Saved',
                    "Notes"         TEXT,
                    "Job"           INTEGER NOT NULL,
                    PRIMARY KEY("ApplicationID" AUTOINCREMENT),
                    FOREIGN KEY("Job") REFERENCES "Jobs"("JobID")
                )
                """;

            using var Rcommand = new SQLiteCommand(createResumes, connection);
            using var Jcommand = new SQLiteCommand(createJobs, connection);
            using var Acommand = new SQLiteCommand(createApplications, connection);

            Rcommand.ExecuteNonQuery();
            Jcommand.ExecuteNonQuery();
            Acommand.ExecuteNonQuery();

            connection.Close();

            return true;
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Database error: {ex.Message}");
            return false;
        }
    }

    public Job GetJobByID(int jobID)
    {
        string query = $"""
            SELECT * 
            FROM Jobs 
            WHERE JobID = {jobID}
            """;

        connection.Open();
        using var select = new SQLiteCommand(query, connection);
        using var row = select.ExecuteReader();

        Job result = new Job();

        while (row.Read())
        {
            result.Id = row.GetInt32(0);
            result.Title = row.GetString(1);
            result.Company = row.GetString(2);
            result.Location = row.GetString(3);
            result.Description = row.GetString(4);
            result.Url = row.GetString(5);
            result.DatePosted = row.GetString(6);
            result.EmploymentType = row.GetString(7);
            result.Salary = row.GetString(8);
            result.Source = row.GetString(9);
        }

        connection.Close();

        return result;
    }

    public int InsertUpdateJob(Job job)
    {
        connection.Open();

        if (job.Id == null)
        {
            string query = """
            INSERT INTO Jobs (Title, Company, Location, Description, Link, PostedDate, EmploymentType, Salary, Source)
            VALUES (@Title, @Company, @Location, @Description, @Link, @PostedDate, @EmploymentType, @Salary, @Source)
            """;

            using var command = new SQLiteCommand(query, connection);
            command.Parameters.AddWithValue("@Title", job.Title ?? "");
            command.Parameters.AddWithValue("@Company", job.Company ?? "");
            command.Parameters.AddWithValue("@Location", job.Location ?? "");
            command.Parameters.AddWithValue("@Description", job.Description ?? "");
            command.Parameters.AddWithValue("@Link", job.Url ?? "");
            command.Parameters.AddWithValue("@PostedDate", job.DatePosted ?? "");
            command.Parameters.AddWithValue("@EmploymentType", job.EmploymentType ?? "");
            command.Parameters.AddWithValue("@Salary", job.Salary ?? "");
            command.Parameters.AddWithValue("@Source", job.Source ?? "");
            command.ExecuteNonQuery();

            using var idCommand = new SQLiteCommand("SELECT last_insert_rowid()", connection);
            int newId = Convert.ToInt32(idCommand.ExecuteScalar());
            connection.Close();
            return newId;
        }
        else
        {
            string query = """
            UPDATE Jobs
            SET
                Title          = @Title,
                Company        = @Company,
                Location       = @Location,
                Description    = @Description,
                Link           = @Link,
                PostedDate     = @PostedDate,
                EmploymentType = @EmploymentType,
                Salary         = @Salary,
                Source         = @Source
            WHERE JobID = @JobID
            """;

            using var command = new SQLiteCommand(query, connection);
            command.Parameters.AddWithValue("@Title", job.Title ?? "");
            command.Parameters.AddWithValue("@Company", job.Company ?? "");
            command.Parameters.AddWithValue("@Location", job.Location ?? "");
            command.Parameters.AddWithValue("@Description", job.Description ?? "");
            command.Parameters.AddWithValue("@Link", job.Url ?? "");
            command.Parameters.AddWithValue("@PostedDate", job.DatePosted ?? "");
            command.Parameters.AddWithValue("@EmploymentType", job.EmploymentType ?? "");
            command.Parameters.AddWithValue("@Salary", job.Salary ?? "");
            command.Parameters.AddWithValue("@Source", job.Source ?? "");
            command.Parameters.AddWithValue("@JobID", job.Id);
            int rowsChanged = command.ExecuteNonQuery();
            connection.Close();
            return rowsChanged;
        }
    }

    public List<Job> GetAllJobs()
    {
        string query = "SELECT * FROM Jobs";
        List<Job> jobs = new List<Job>();

        connection.Open();
        using var select = new SQLiteCommand(query, connection);
        using var row = select.ExecuteReader();

        if (row.HasRows)
        {
            while (row.Read())
            {
                Job job = new Job();
                job.Id = row.GetInt32(0);
                job.Title = row.IsDBNull(1) ? null : row.GetString(1);
                job.Company = row.IsDBNull(2) ? null : row.GetString(2);
                job.Location = row.IsDBNull(3) ? null : row.GetString(3);
                job.Description = row.IsDBNull(4) ? null : row.GetString(4);
                job.Url = row.IsDBNull(5) ? null : row.GetString(5);
                job.DatePosted = row.IsDBNull(6) ? null : row.GetString(6);
                job.EmploymentType = row.IsDBNull(7) ? null : row.GetString(7);
                job.Salary = row.IsDBNull(8) ? null : row.GetString(8);
                job.Source = row.IsDBNull(9) ? null : row.GetString(9);
                jobs.Add(job);
            }
        }

        connection.Close();
        return jobs;
    }

    public int GetLastInsertedID()
    {
        connection.Open();
        using var command = new SQLiteCommand("SELECT last_insert_rowid()", connection);
        int id = Convert.ToInt32(command.ExecuteScalar());
        connection.Close();
        return id;
    }

    public int DeleteJobByID(int jobID)
    {
        string query = $"""
            DELETE 
            FROM Jobs 
            WHERE JobID = {jobID}
            """;

        connection.Open();

        using var command = new SQLiteCommand(query, connection);
        int rowsDeleted = command.ExecuteNonQuery();

        connection.Close();

        return rowsDeleted;
    }

    public List<Resume> GetResumes()
    {
        List<Resume> resumes = new List<Resume>();
        connection.Open();
        using var select = new SQLiteCommand("SELECT * FROM Resumes", connection);
        using var row = select.ExecuteReader();
        if (row.HasRows)
        {
            while (row.Read())
            {
                resumes.Add(new Resume
                {
                    Id = row.GetInt32(0),
                    Name = row.IsDBNull(1) ? null : row.GetString(1),
                    Address = row.IsDBNull(2) ? null : row.GetString(2),
                    Email = row.IsDBNull(3) ? null : row.GetString(3),
                    PhoneNumber = row.IsDBNull(4) ? null : row.GetString(4),
                    Skills = row.IsDBNull(5) ? new() : row.GetString(5).Split('|').ToList(),
                    Projects = row.IsDBNull(6) ? new() : row.GetString(6).Split('|').ToList(),
                    Awards = row.IsDBNull(7) ? new() : row.GetString(7).Split('|').ToList(),
                    Experiences = row.IsDBNull(8) ? new() : row.GetString(8).Split('|').ToList(),
                    IsDefault = row.GetInt32(9) == 1
                });
            }
        }
        connection.Close();
        return resumes;
    }

    public Resume? GetResumeByID(int resumeID)
    {
        connection.Open();
        using var select = new SQLiteCommand($"SELECT * FROM Resumes WHERE ResumeID = {resumeID}", connection);
        using var row = select.ExecuteReader();
        Resume? result = null;
        if (row.Read())
        {
            result = new Resume
            {
                Id = row.GetInt32(0),
                Name = row.IsDBNull(1) ? null : row.GetString(1),
                Address = row.IsDBNull(2) ? null : row.GetString(2),
                Email = row.IsDBNull(3) ? null : row.GetString(3),
                PhoneNumber = row.IsDBNull(4) ? null : row.GetString(4),
                Skills = row.IsDBNull(5) ? new() : row.GetString(5).Split('|').ToList(),
                Projects = row.IsDBNull(6) ? new() : row.GetString(6).Split('|').ToList(),
                Awards = row.IsDBNull(7) ? new() : row.GetString(7).Split('|').ToList(),
                Experiences = row.IsDBNull(8) ? new() : row.GetString(8).Split('|').ToList(),
                IsDefault = row.GetInt32(9) == 1
            };
        }
        connection.Close();
        return result;
    }

    public int InsertUpdateResume(Resume resume)
    {
        connection.Open();
        if (resume.Id == null)
        {
            string query = """
                INSERT INTO Resumes (Name, Address, Email, PhoneNumber, Skills, Projects, Awards, Experiences, IsDefault)
                VALUES (@Name, @Address, @Email, @PhoneNumber, @Skills, @Projects, @Awards, @Experiences, @IsDefault)
                """;
            using var command = new SQLiteCommand(query, connection);
            command.Parameters.AddWithValue("@Name", resume.Name ?? "");
            command.Parameters.AddWithValue("@Address", resume.Address ?? "");
            command.Parameters.AddWithValue("@Email", resume.Email ?? "");
            command.Parameters.AddWithValue("@PhoneNumber", resume.PhoneNumber ?? "");
            command.Parameters.AddWithValue("@Skills", string.Join("|", resume.Skills ?? new()));
            command.Parameters.AddWithValue("@Projects", string.Join("|", resume.Projects ?? new()));
            command.Parameters.AddWithValue("@Awards", string.Join("|", resume.Awards ?? new()));
            command.Parameters.AddWithValue("@Experiences", string.Join("|", resume.Experiences ?? new()));
            command.Parameters.AddWithValue("@IsDefault", resume.IsDefault ? 1 : 0);
            command.ExecuteNonQuery();
            using var idCommand = new SQLiteCommand("SELECT last_insert_rowid()", connection);
            int newId = Convert.ToInt32(idCommand.ExecuteScalar());
            connection.Close();
            return newId;
        }
        else
        {
            string query = """
                UPDATE Resumes SET
                    Name        = @Name,
                    Address     = @Address,
                    Email       = @Email,
                    PhoneNumber = @PhoneNumber,
                    Skills      = @Skills,
                    Projects    = @Projects,
                    Awards      = @Awards,
                    Experiences = @Experiences,
                    IsDefault   = @IsDefault
                WHERE ResumeID = @ResumeID
                """;
            using var command = new SQLiteCommand(query, connection);
            command.Parameters.AddWithValue("@Name", resume.Name ?? "");
            command.Parameters.AddWithValue("@Address", resume.Address ?? "");
            command.Parameters.AddWithValue("@Email", resume.Email ?? "");
            command.Parameters.AddWithValue("@PhoneNumber", resume.PhoneNumber ?? "");
            command.Parameters.AddWithValue("@Skills", string.Join("|", resume.Skills ?? new()));
            command.Parameters.AddWithValue("@Projects", string.Join("|", resume.Projects ?? new()));
            command.Parameters.AddWithValue("@Awards", string.Join("|", resume.Awards ?? new()));
            command.Parameters.AddWithValue("@Experiences", string.Join("|", resume.Experiences ?? new()));
            command.Parameters.AddWithValue("@IsDefault", resume.IsDefault ? 1 : 0);
            command.Parameters.AddWithValue("@ResumeID", resume.Id);
            int rowsChanged = command.ExecuteNonQuery();
            connection.Close();
            return rowsChanged;
        }
    }

    public void SetDefaultResume(int resumeID)
    {
        connection.Open();
        using var clearCommand = new SQLiteCommand("UPDATE Resumes SET IsDefault = 0", connection);
        clearCommand.ExecuteNonQuery();
        using var setCommand = new SQLiteCommand("UPDATE Resumes SET IsDefault = 1 WHERE ResumeID = @ResumeID", connection);
        setCommand.Parameters.AddWithValue("@ResumeID", resumeID);
        setCommand.ExecuteNonQuery();
        connection.Close();
    }

    public Resume? GetDefaultResume()
    {
        connection.Open();
        using var select = new SQLiteCommand("SELECT * FROM Resumes WHERE IsDefault = 1 LIMIT 1", connection);
        using var row = select.ExecuteReader();
        Resume? result = null;
        if (row.Read())
        {
            result = new Resume
            {
                Id = row.GetInt32(0),
                Name = row.IsDBNull(1) ? null : row.GetString(1),
                Address = row.IsDBNull(2) ? null : row.GetString(2),
                Email = row.IsDBNull(3) ? null : row.GetString(3),
                PhoneNumber = row.IsDBNull(4) ? null : row.GetString(4),
                Skills = row.IsDBNull(5) ? new() : row.GetString(5).Split('|').ToList(),
                Projects = row.IsDBNull(6) ? new() : row.GetString(6).Split('|').ToList(),
                Awards = row.IsDBNull(7) ? new() : row.GetString(7).Split('|').ToList(),
                Experiences = row.IsDBNull(8) ? new() : row.GetString(8).Split('|').ToList(),
                IsDefault = true
            };
        }
        connection.Close();
        return result;
    }

    public int InsertUpdateApplication(Application application)
    {
        connection.Open();

        if (application.Id == null)
        {
            string query = """
            INSERT INTO Applications (ResumeID, Date, Status, Notes, Job)
            VALUES (@ResumeID, @Date, @Status, @Notes, @JobID)
            """;

            using var command = new SQLiteCommand(query, connection);
            command.Parameters.AddWithValue("@ResumeID", application.Resume?.Id ?? (object)DBNull.Value);
            command.Parameters.AddWithValue("@Date", application.Date ?? "");
            command.Parameters.AddWithValue("@Status", application.Status ?? "Saved");
            command.Parameters.AddWithValue("@Notes", application.Notes ?? (object)DBNull.Value);
            command.Parameters.AddWithValue("@JobID", application.Job.Id);
            int rowsChanged = command.ExecuteNonQuery();
            connection.Close();
            return rowsChanged;
        }
        else
        {
            string query = """
            UPDATE Applications
            SET
                ResumeID = @ResumeID,
                Date     = @Date,
                Status   = @Status,
                Notes    = @Notes,
                Job      = @JobID
            WHERE ApplicationID = @ApplicationID
            """;

            using var command = new SQLiteCommand(query, connection);
            command.Parameters.AddWithValue("@ResumeID", application.Resume?.Id ?? (object)DBNull.Value);
            command.Parameters.AddWithValue("@Date", application.Date ?? "");
            command.Parameters.AddWithValue("@Status", application.Status ?? "Saved");
            command.Parameters.AddWithValue("@Notes", application.Notes ?? (object)DBNull.Value);
            command.Parameters.AddWithValue("@JobID", application.Job.Id);
            command.Parameters.AddWithValue("@ApplicationID", application.Id);
            int rowsChanged = command.ExecuteNonQuery();
            connection.Close();
            return rowsChanged;
        }
    }


    public int DeleteResumeByID(int resumeID)
    {
        connection.Open();
        using var command = new SQLiteCommand($"DELETE FROM Resumes WHERE ResumeID = {resumeID}", connection);
        int rowsDeleted = command.ExecuteNonQuery();
        connection.Close();
        return rowsDeleted;
    }

    public List<Application> GetApplications()
    {
        // Use a JOIN to get all data in one query, avoiding nested connection calls
        string query = """
        SELECT 
            a.ApplicationID, a.Date, a.Status, a.Notes,
            j.JobID, j.Title, j.Company, j.Location, j.Description,
            j.Link, j.PostedDate, j.EmploymentType, j.Salary, j.Source,
            a.ResumeID
        FROM Applications a
        JOIN Jobs j ON a.Job = j.JobID
        """;

        List<Application> applications = new List<Application>();

        connection.Open();
        using var select = new SQLiteCommand(query, connection);
        using var row = select.ExecuteReader();

        if (row.HasRows)
        {
            while (row.Read())
            {
                Application app = new Application();
                app.Id = row.GetInt32(0);
                app.Date = row.GetString(1);
                app.Status = row.GetString(2);
                app.Notes = row.IsDBNull(3) ? null : row.GetString(3);

                app.Job = new Job
                {
                    Id = row.GetInt32(4),
                    Title = row.IsDBNull(5) ? null : row.GetString(5),
                    Company = row.IsDBNull(6) ? null : row.GetString(6),
                    Location = row.IsDBNull(7) ? null : row.GetString(7),
                    Description = row.IsDBNull(8) ? null : row.GetString(8),
                    Url = row.IsDBNull(9) ? null : row.GetString(9),
                    DatePosted = row.IsDBNull(10) ? null : row.GetString(10),
                    EmploymentType = row.IsDBNull(11) ? null : row.GetString(11),
                    Salary = row.IsDBNull(12) ? null : row.GetString(12),
                    Source = row.IsDBNull(13) ? null : row.GetString(13)
                };

                // Resume is set minimally — just the ID to avoid nested queries
                app.Resume = new Resume { Id = row.GetInt32(14) };

                applications.Add(app);
            }
        }

        connection.Close();
        return applications;
    }

    public Application GetApplicationByID(int applicationID)
    {
        string query = $"""
            SELECT *
            FROM Applications
            WHERE ApplicationID = {applicationID}
            """;

        Application result = new Application();

        connection.Open();
        using var select = new SQLiteCommand(query, connection);
        using var row = select.ExecuteReader();

        if (row.HasRows)
        {
            while (row.Read())
            {
                result.Id = row.GetInt32(0);
                result.Resume = GetResumeByID(row.GetInt32(1));
                result.Date = row.GetString(2);
                result.Status = row.GetString(3);
                result.Notes = row.IsDBNull(4) ? null : row.GetString(4);
                result.Job = GetJobByID(row.GetInt32(5));
            }
        }

        connection.Close();

        return result;
    }

    public int DeleteApplicationByID(int applicationID)
    {
        string query = $"""
            DELETE 
            FROM Applications 
            WHERE ApplicationID = {applicationID}
            """;

        connection.Open();

        using var command = new SQLiteCommand(query, connection);
        int rowsDeleted = command.ExecuteNonQuery();

        connection.Close();

        return rowsDeleted;
    }
}
