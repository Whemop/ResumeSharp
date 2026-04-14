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

            string createResumes = $"""
                CREATE TABLE "Resumes" (
                	"ResumeID"	INTEGER NOT NULL UNIQUE,
                	"Name"	TEXT NOT NULL,
                	"Address"	TEXT NOT NULL,
                	"Email"	TEXT NOT NULL,
                	"PhoneNumber"	TEXT NOT NULL,
                	"Skills"	TEXT NOT NULL,
                	"Projects"	TEXT,
                	"Awards"	TEXT,
                	"Experiences"	TEXT,
                	PRIMARY KEY("ResumeID" AUTOINCREMENT)
                )
                """;
            string createJobs = $"""
                CREATE TABLE "Jobs" (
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
                CREATE TABLE "Applications" (
                	"ApplicationID"	INTEGER NOT NULL UNIQUE,
                	"ResumeID"	INTEGER NOT NULL,
                	"Date"	TEXT NOT NULL,
                	"Status"	INTEGER NOT NULL,
                	"Job"	INTEGER NOT NULL,
                	PRIMARY KEY("ApplicationID" AUTOINCREMENT),
                	FOREIGN KEY("Job") REFERENCES "Jobs"("JobID"),
                	FOREIGN KEY("ResumeID") REFERENCES "Resumes"("ResumeID")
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
        string query = "";
        if (job.Id == null)
        {
            query = $"""
                INSERT INTO Jobs (Title, Company, Location, Description, Link, PostedDate, EmploymentType, Salary, Source)
                VALUES ('{job.Title}','{job.Company}','{job.Location}','{job.Description}','{job.Url}','{job.DatePosted}','{job.EmploymentType}','{job.Salary}','{job.Source}')
                """;
        }
        else
        {
            query = $"""
                UPDATE Jobs
                SET
                	Title = '{job.Title}',
                	Company = '{job.Company}',
                	Location = '{job.Location}',
                	Description = '{job.Description}',
                	Link = '{job.Url}',
                	PostedDate = '{job.DatePosted}',
                	EmploymentType = '{job.EmploymentType}',
                	Salary = '{job.Salary}',
                	Source = '{job.Source}'
                WHERE JobID = {job.Id}
                """;
        }

        connection.Open();
        using var command = new SQLiteCommand(query, connection);

        int rowsChanged = command.ExecuteNonQuery();

        connection.Close();
        return rowsChanged;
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
        string query = $"""
            SELECT *
            FROM Resumes
            """;

        List<Resume> resumes = new List<Resume>();

        connection.Open();
        using var select = new SQLiteCommand(query, connection);
        using var row = select.ExecuteReader();

        if (row.HasRows)
        {
            while (row.Read())
            {
                Resume currResume = new Resume();
                currResume.Id = row.GetInt32(0);
                currResume.Name = row.GetString(1);
                currResume.Address = row.GetString(2);
                currResume.Email = row.GetString(3);
                currResume.PhoneNumber = row.GetString(4);
                currResume.Skills = row.GetString(5).Split('|').ToList();
                currResume.Projects = row.GetString(6).Split('|').ToList();
                currResume.Awards = row.GetString(7).Split('|').ToList();
                currResume.Experiences = row.GetString(8).Split('|').ToList();
                resumes.Add(currResume);
            }
        }

        connection.Close();

        return resumes;
    }

    public Resume GetResumeByID(int resumeID)
    {
        string query = $"""
            SELECT *
            FROM Resumes
            WHERE ResumeID = {resumeID}
            """;

        Resume result = new Resume();

        connection.Open();
        using var select = new SQLiteCommand(query, connection);
        using var row = select.ExecuteReader();

        while (row.Read())
        {
            result.Id = row.GetInt32(0);
            result.Name = row.GetString(1);
            result.Address = row.GetString(2);
            result.Email = row.GetString(3);
            result.PhoneNumber = row.GetString(4);
            result.Skills = row.GetString(5).Split('|').ToList();
            result.Projects = row.GetString(6).Split('|').ToList();
            result.Awards = row.GetString(7).Split('|').ToList();
            result.Experiences = row.GetString(8).Split('|').ToList();
        }

        connection.Close();

        return result;
    }

    public int InsertUpdateResume(Resume resume)
    {
        string query = "";
        if (resume.Id == null)
        {
            query = $"""
                INSERT INTO Resumes (Name, Address, Email, PhoneNumber, Skills, Projects, Awards, Experiences)
                VALUES ('{resume.Name}','{resume.Address}','{resume.Email}','{resume.PhoneNumber}',
                        '{string.Join("|", resume.Skills)}','{string.Join("|", resume.Projects)}',
                        '{string.Join("|", resume.Awards)}','{string.Join("|", resume.Experiences)}')
                """;
        }
        else
        {
            query = $"""
                UPDATE Resumes
                SET
                	Name = '{resume.Name}',
                    Address = '{resume.Address}',
                    Email = '{resume.Email}',
                    PhoneNumber = '{resume.PhoneNumber}',
                    Skills = '{string.Join("|", resume.Skills)}',
                    Projects = '{string.Join("|", resume.Projects)}',
                    Awards = '{string.Join("|", resume.Awards)}',
                    Experiences '{string.Join("|", resume.Experiences)}'
                WHERE ResumeID = {resume.Id}
                """;
        }

        connection.Open();
        using var command = new SQLiteCommand(query, connection);

        int rowsChanged = command.ExecuteNonQuery();

        connection.Close();
        return rowsChanged;
    }

    public int DeleteResumeByID(int resumeID)
    {
        string query = $"""
            DELETE 
            FROM Resumes 
            WHERE ResumeID = {resumeID}
            """;

        connection.Open();

        using var command = new SQLiteCommand(query, connection);
        int rowsDeleted = command.ExecuteNonQuery();

        connection.Close();

        return rowsDeleted;
    }

    public List<Application> GetApplications()
    {
        string query = $"""
            SELECT *
            FROM Applications
            """;

        List<Application> applications = new List<Application>();

        connection.Open();
        using var select = new SQLiteCommand(query, connection);
        using var row = select.ExecuteReader();

        if (row.HasRows)
        {
            while (row.Read())
            {
                Application currApplication = new Application();
                currApplication.Id = row.GetInt32(0);
                currApplication.Resume = GetResumeByID(row.GetInt32(1));
                currApplication.Date = row.GetString(2);
                currApplication.Status = row.GetInt32(3);
                currApplication.Job = GetJobByID(row.GetInt32(4));
                applications.Add(currApplication);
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
                result.Status = row.GetInt32(3);
                result.Job = GetJobByID(row.GetInt32(4));
            }
        }

        connection.Close();

        return result;
    }

    public int InsertUpdateApplication(Application application)
    {
        string query = "";
        if (application.Id == null)
        {
            query = $"""
                INSERT INTO Applications (ResumeID, Date, Status, Job)
                VALUES ('{application.Resume.Id}','{application.Date}','{application.Status}','{application.Job.Id}')
                """;
        }
        else
        {
            query = $"""
                UPDATE Applications
                SET
                	ResumeID = '{application.Resume.Id}',
                    Date = '{application.Date}',
                    Status = '{application.Status}',
                    Job = '{application.Job.Id}',
                WHERE ResumeID = {application.Id}
                """;
        }

        connection.Open();
        using var command = new SQLiteCommand(query, connection);

        int rowsChanged = command.ExecuteNonQuery();

        connection.Close();
        return rowsChanged;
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
