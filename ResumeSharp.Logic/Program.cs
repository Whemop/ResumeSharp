// ============================================================
// Program.cs
// Project: ResumeSharp.Logic
//
// Purpose:
// Entry point and configuration for the ResumeSharp Logic API.
// Sets up the ASP.NET Core web application, registers all
// services and providers for dependency injection, configures
// middleware, and warms up the Python parser before accepting
// any incoming requests.
//
// Port: https://localhost:7023 (development)
//
// Key Design Decisions:
// - Job search providers are Scoped (new instance per request)
// - JobSearchService is Scoped (depends on scoped providers)
// - ResumeParserService is Singleton (Python.NET can only
//   initialize once per process — must not be Scoped)
//
// Parser Warmup:
// The parser is resolved and initialized synchronously before
// app.Run() so the Python ML models are fully loaded before
// the first request arrives. This prevents the first upload
// from timing out while models are loading. Startup will appear
// to hang for a few minutes — this is expected behavior.
// Watch for "Parser ready." in the terminal before using the app.
//
// API Keys:
// API keys are NOT stored in this file or in appsettings.json.
// They are stored in User Secrets (development) which are
// automatically merged with appsettings.json by ASP.NET Core.
// See appsettings.example.json for the required key structure.
// Each developer must set up their own User Secrets locally.
//
// ============================================================

using ResumeSharp.Logic.Providers;
using ResumeSharp.Logic.Services;

var builder = WebApplication.CreateBuilder(args);

// --- Register controllers and Swagger ---
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// --- Register HttpClient ---
builder.Services.AddHttpClient();

// --- Register job search providers ---
builder.Services.AddScoped<IJobSearchProvider, AdzunaProvider>();
builder.Services.AddScoped<IJobSearchProvider, JSearchProvider>();
builder.Services.AddScoped<IJobSearchProvider, JoobleProvider>();

// --- Register the wrapper services ---
builder.Services.AddScoped<JobSearchService>();

// --- Register the resume parser service ---
builder.Services.AddSingleton<ResumeParserService>();

// --- Allow file uploads up to 10MB ---
builder.Services.Configure<Microsoft.AspNetCore.Http.Features.FormOptions>(options =>
{
    options.MultipartBodyLengthLimit = 10 * 1024 * 1024;
});

// --- Allow requests from the Blazor client
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowClient", policy =>
    {
        policy.WithOrigins("https://localhost:7033")
        .AllowAnyHeader()
        .AllowAnyMethod();
    });
});

var app = builder.Build();

// --- Configure the HTTP request pipeline ---
if (app.Environment.IsDevelopment())
{
    // app.UseSwagger();
    // app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseCors("AllowClient");
app.UseAuthorization();
app.MapControllers();

// --- Parser warmup ---
// Resolves the singleton ResumeParserService before app.Run() so the
// Python engine and ML models are fully loaded before any requests arrive.
// This blocks startup intentionally — do not move this after app.Run().
// The terminal will show model download/load progress during this step.
// Wait for "Parser ready." before using the app.
Console.WriteLine("Warming up parser - this may take a few minutes on first launch...");
var parserService = app.Services.GetRequiredService<ResumeParserService>();
Console.WriteLine("Parser ready.");

// Ensure the Database directory exists before initializing
var dbDir = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Database");
Directory.CreateDirectory(dbDir); // Safe to call even if it already exists

var db = new Database();
if (!db.InitializeDatabaseTables())
    Console.WriteLine("Database initialization failed or tables already exist.");
else
    Console.WriteLine("Database initialized successfully.");

app.Run();
