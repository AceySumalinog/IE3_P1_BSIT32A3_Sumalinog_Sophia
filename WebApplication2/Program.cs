using Microsoft.EntityFrameworkCore;
using IE3_P1.Data;
using IE3_P1.Repositories;
using Microsoft.Extensions.FileProviders;

var builder = WebApplication.CreateBuilder(args);

// Database
builder.Services.AddDbContext<SqliteDbContext>(options =>
    options.UseSqlite(
        builder.Configuration.GetConnectionString("DefaultConnection")));

// Repository registrations
builder.Services.AddScoped<IStudentsRepository, StudentsRepository>();
builder.Services.AddScoped<ICoursesRepository, CoursesRepository>();
builder.Services.AddScoped<ISubjectsRepository, SubjectsRepository>();
builder.Services.AddScoped<IEnrollmentsRepository, EnrollmentsRepository>();

// CORS
builder.Services.AddCors(options =>
    options.AddDefaultPolicy(policy =>
        policy.AllowAnyOrigin()
              .AllowAnyHeader()
              .AllowAnyMethod()));

builder.Services.AddControllers();
builder.Services.AddOpenApi();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Development
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwaggerUI();
    app.UseSwagger();
}

// Static files
app.UseDefaultFiles();
app.UseStaticFiles();

var repoRootWwwroot = Path.GetFullPath(
    Path.Combine(app.Environment.ContentRootPath, "..", "wwwroot"));

if (Directory.Exists(repoRootWwwroot))
{
    app.UseDefaultFiles(new DefaultFilesOptions
    {
        FileProvider = new PhysicalFileProvider(repoRootWwwroot),
        DefaultFileNames = new List<string>
        {
            "instructions.html", "index.html", "index.htm",
            "default.html", "default.htm"
        }
    });

    app.UseStaticFiles(new StaticFileOptions
    {
        FileProvider = new PhysicalFileProvider(repoRootWwwroot)
    });
}

app.UseHttpsRedirection();
app.UseCors();
app.UseAuthorization();

app.MapControllers();

app.MapGet("/api/instructions", (IWebHostEnvironment env) =>
{
    var instructionsDir = Path.GetFullPath(
        Path.Combine(env.ContentRootPath, "..", "Instructions"));

    var files = new List<InstructionFile>();

    if (Directory.Exists(instructionsDir))
    {
        files = Directory.EnumerateFiles(
                instructionsDir, "*.md", SearchOption.TopDirectoryOnly)
            .OrderBy(Path.GetFileName, StringComparer.OrdinalIgnoreCase)
            .Select(path => new InstructionFile(
                Path.GetFileName(path)!, File.ReadAllText(path)))
            .ToList();
    }

    return Results.Ok(files);
});

app.Run();

record InstructionFile(string Name, string Content);
