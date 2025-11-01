using DocumentAssistant.API.Infrastructure;
using DocumentAssistant.API.Infrastructure.API;
using iText.Kernel.Pdf;
using iText.Kernel.Pdf.Canvas.Parser;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddHttpClient<IAiApiClient, OllamaApiClient>(o => 
{
    o.Timeout = TimeSpan.FromMinutes(5);
    o.BaseAddress = new Uri(builder.Configuration["AI:BaseUrl"]!);
});

builder.Services.AddSqlite<DocumentDbContext>(builder.Configuration.GetConnectionString("DocumentDatabase"));

// Add Swagger services
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.MapGet("/api/documents/list", async (DocumentDbContext dbContext) =>
{
    var documents = await dbContext.Documents.ToListAsync();
    return Results.Ok(documents);
});

app.MapGet("/api/documents/{title:required}/summary", async (string title, DocumentDbContext dbContext, IAiApiClient aiApiClient) =>
{
    var documents = await dbContext.Documents.FirstOrDefaultAsync(d => d.Title == title);
    if(documents == null)
    {
        return Results.NotFound(new { Message = $"Document with title '{title}' not found." });
    }

    return Results.Ok(new { 
        documents.Title,
        Summary = await aiApiClient.GenerateSummaryAsync(documents.Content)
    });
});


app.MapPost("/api/documents/upload", async (IFormFile document, DocumentDbContext dbContext) =>
{
    if (document == null || document.Length == 0)
    {
        return Results.BadRequest(new { Message = "No document uploaded." });
    }
    else if (document.Length > 10 * 1024 * 1024) // 10 MB limit
    {
        return Results.BadRequest(new { Message = "Document size exceeds the 10 MB limit." });
    }
    else if (!document.ContentType.Equals("application/pdf", StringComparison.OrdinalIgnoreCase))
    {
        return Results.BadRequest(new { Message = "Unsupported document format. Please upload a PDF document." });
    }


    using (PdfReader reader = new PdfReader(document.OpenReadStream()))
    using (PdfDocument pdf = new PdfDocument(reader))
    {

        var textBuilder = new System.Text.StringBuilder();
        for (int i = 1; i <= pdf.GetNumberOfPages(); i++)
        {
            textBuilder.Append(PdfTextExtractor.GetTextFromPage(pdf.GetPage(i)));
            
            textBuilder.AppendLine();
        }

        dbContext.Documents.Add(new DocumentAssistant.API.Models.Document
        {
            Title = document.FileName.Split('.').FirstOrDefault() ?? "Untitled",
            Content = textBuilder.ToString(),
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTimeOffset.UtcNow
        });

        await dbContext.SaveChangesAsync();
    }


    return Results.Ok(new { Message = $"Received document: {document.FileName}, Size: {document.Length} bytes" });
})
.DisableAntiforgery() // Development purpose only
.WithName("FileUpload");

app.MapGet("/api/documents/check", () => "Document Assistant API is running.");


app.Run();

