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
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseCors("AllowClient");
app.UseAuthorization();
app.MapControllers();

app.Run();
