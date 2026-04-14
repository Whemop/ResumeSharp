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
                	"Name"	INTEGER NOT NULL,
                	"Address"	INTEGER NOT NULL,
                	"Email"	INTEGER NOT NULL,
                	"PhoneNumber"	INTEGER NOT NULL,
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
}
