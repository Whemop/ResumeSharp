using System.Data.SQLite;

// Database
string databaseToConnect = "test";
string connectionString = $"Data Source=.\\Database\\{databaseToConnect}.db;Version=3;";
SQLiteConnection connection = new SQLiteConnection(connectionString);

try {
    connection.Open();
    Console.WriteLine("SQLite Connected.");

    // SELECT
    string selectQuery = "SELECT * FROM songs";
    using var select = new SQLiteCommand(selectQuery, connection);
    using var reader = select.ExecuteReader();

    int rowNumber = 0;
    while (reader.Read()) {
        Console.WriteLine($"{rowNumber} | {reader.GetInt32(0)} {reader.GetInt32(1)} {reader.GetString(2)} {reader.GetString(3)}"); rowNumber++;
    }
}
catch (Exception ex) {
    Console.WriteLine($"SQLite Operation Failed ({ex.Message})");
}
finally {
    connection.Close();
}


// API Server
var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/", () => "Hello World!");

app.Run();
