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
        connectionString = $"Data Source=.\\Database\\{dbName}.db;Version=3;";
        connection = new SQLiteConnection(connectionString);
    }
    public Database(string databaseName)
    {
        dbName = databaseName;
        connectionString = $"Data Source=.\\Database\\{dbName}.db;Version=3;";
        connection = new SQLiteConnection(connectionString);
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
        if (job.Id == NULL)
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
        return rowChanged;
    }

}

//try {
//    connection.Open();
//    Console.WriteLine("SQLite Connected.");

//    // SELECT
//    string selectQuery = "SELECT * FROM songs";
//    using var select = new SQLiteCommand(selectQuery, connection);
//    using var reader = select.ExecuteReader();

//    int rowNumber = 0;
//    while (reader.Read()) {
//        Console.WriteLine($"{rowNumber} | {reader.GetInt32(0)} {reader.GetInt32(1)} {reader.GetString(2)} {reader.GetString(3)}"); rowNumber++;
//    }
//}
//catch (Exception ex) {
//    Console.WriteLine($"SQLite Operation Failed ({ex.Message})");
//}
//finally {
//    connection.Close();
//}


// API Server
//var builder = WebApplication.CreateBuilder(args);
//var app = builder.Build();

//app.MapGet("/", () => "Hello World!");

//app.Run();
