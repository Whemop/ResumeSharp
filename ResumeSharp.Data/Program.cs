using System.Data.SQLite;

SQLiteConnection connection = new SQLiteConnection(connectionString);

public class Database
{
    public string dbName = "db_resumesharp";  // Default database to connect to
    #pragma warning disable IDE0044 // Ignore Add readonly modifier warning
    private string connectionString;
    #pragma warning restore IDE0044 // Undo Ignore ^

    public Database() 
    {
        connectionString = $"Data Source=.\\Database\\{dbName}.db;Version=3;";
    }
    public Database(string databaseName)
    {
        dbName = databaseName;
        connectionString = $"Data Source=.\\Database\\{dbName}.db;Version=3;";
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
