using System;
using System.Collections.Generic;
using System.Text;
using ResumeApp.Models;
using ResumeApp.Providers;
using Microsoft.Extensions.Configuration;
using ResumeApp.Services;

// Added this stuff to test the python interop in place with your stuff. - Nathan
#region Python.NET Test 
using Python.Runtime;

Runtime.PythonDLL = $"C:\\Users\\{Environment.UserName}\\AppData\\Local\\Python\\pythoncore-3.11-64\\python311.dll";
PythonEngine.Initialize();
using (Py.GIL())
{
    // NOTES ABOUT IMPORTING FROM A FILE - Nathan (3/25/2026)
    //  - For the script file (here as ./Scripts/testing.py), the "Copy to Output Directory" property needs to be set to "Copy Always".
    //  - The path to import statement syntax is from "Path/File.py" to "Path.File".
    dynamic script = Py.Import("Scripts.testing");
    dynamic result = script.add(6, 7);
    Console.WriteLine($"DEBUG: 6 + 7 = {result}");
}
#endregion

// --- Load config from appsettings.json ---
var config = new ConfigurationBuilder()
    .SetBasePath(Directory.GetCurrentDirectory())
    .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
    .Build();

// --- Set up HttpClient ---
var httpClient = new HttpClient();

// --- Initialize providers ---
var providers = new List<IJobSearchProvider>
{
    new AdzunaProvider(httpClient, config),
    new JSearchProvider(httpClient, config),
    new JoobleProvider(httpClient, config)
};

// --- Initialize wrapper service ---
var JobSearchService = new JobSearchService(providers);

// --- Build a test query ---
// This is standing in for what the resume parser will eventually produce
var query = new JobSearchQuery
{
    Keywords = new List<string> { "software engineer", "C#", ".NET" },
    Location = "New York",
    RemoteOnly = false,
    ResultsPerProvider = 5,
};

// --- Run Search across all configured providers ---
Console.WriteLine($"Searching for: {query.GetKeywordString()}");
Console.WriteLine(new string('-', 50));

var searchResult = await JobSearchService.SearchAsync(query);

// --- Print provider summaries ---
foreach (var summary in searchResult.ProviderSummaries)
{
    if (summary.HadError)
        Console.WriteLine($"[{summary.ProviderName}] Error: {summary.ErrorMessage}");
    else
        Console.WriteLine($"[{summary.ProviderName}] {summary.ResultCount} results returned");
}

Console.WriteLine(new string('-', 50));
Console.WriteLine($"Total after duplication: {searchResult.TotalFound}");
Console.WriteLine();

// --- Print results ---
foreach (var job in searchResult.Jobs)
{
    Console.WriteLine($"[{job.Source}] {job.Title}");
    Console.WriteLine($"  Company  : {job.Company}");
    Console.WriteLine($"  Location : {job.Location}");
    Console.WriteLine($"  Salary   : {job.Salary ?? "Not Listed"}");
    Console.WriteLine($"  Posted   : {job.DatePosted}");
    Console.WriteLine($"  URL      : {job.Url}");
    Console.WriteLine();
}

