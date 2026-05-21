using HelpDesk.Results.Models;
using HelpDesk.Results.Services;
using HelpDesk.Results.Results;

var builder = WebApplication.CreateBuilder(args);

// Регистрация сервисов
builder.Services.AddSingleton<ITicketRepository, InMemoryTicketRepository>();

var app = builder.Build();

// Обработка исключений
if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}
else
{
    app.UseExceptionHandler("/error/exception");
}

// Обработка HTTP-ошибок (404, 401, 403 и т.д.)
app.UseStatusCodePagesWithReExecute("/error/status/{0}");

// Статические файлы (для readme.txt)
app.UseStaticFiles();

// ========================
// МАРШРУТЫ RESULTS API
// ========================

// Главная страница через собственный IResult
app.MapGet("/", () => Results.Extensions.Html(@"
<!DOCTYPE html>
<html>
<head><title>HelpDesk.Results</title></head>
<body>
<h1>HelpDesk.Results — Учебный сервис заявок</h1>
<ul>
<li><a href='/about/text'>About Text</a></li>
<li><a href='/about/content'>About Content</a></li>
<li><a href='/api/tickets'>All Tickets (JSON)</a></li>
<li><a href='/api/tickets/1'>Ticket #1</a></li>
<li><a href='/api/tickets/999'>Non-existent Ticket (404)</a></li>
<li><a href='/api/tickets/create?title=Test&priority=1'>Create Ticket</a></li>
<li><a href='/api/tickets/create?priority=1'>Create without title (400)</a></li>
<li><a href='/status/unauthorized'>Unauthorized (401)</a></li>
<li><a href='/status/forbidden'>Forbidden (403)</a></li>
<li><a href='/status/custom/418'>Custom 418</a></li>
<li><a href='/redirect/old-tickets'>Redirect to /api/tickets</a></li>
<li><a href='/redirect/ticket/1'>Redirect to ticket #1</a></li>
<li><a href='/files/readme'>Download README</a></li>
<li><a href='/throw'>Throw Exception</a></li>
<li><a href='/unknown'>Unknown route (404)</a></li>
</ul>
</body>
</html>
"));

// About text
app.MapGet("/about/text", () => Results.Text("This is a simple text response."));

// About content with explicit MIME type and encoding
app.MapGet("/about/content", () => Results.Content("This is content with custom MIME type.", "text/plain", System.Text.Encoding.UTF8));

// API: Get all tickets
app.MapGet("/api/tickets", (ITicketRepository repo) => Results.Json(repo.GetAll()));

// API: Get ticket by ID
app.MapGet("/api/tickets/{id:int}", (int id, ITicketRepository repo) =>
{
    var ticket = repo.GetById(id);
    return ticket is null
        ? Results.NotFound(new { message = $"Ticket {id} not found" })
        : Results.Ok(ticket);
}).WithName("ticket-details"); // Именованный маршрут для redirectToRoute

// API: Create ticket
app.MapGet("/api/tickets/create", (string? title, int priority, ITicketRepository repo) =>
{
    if (string.IsNullOrWhiteSpace(title))
        return Results.BadRequest(new { message = "Title is required" });

    var created = repo.Create(title, priority);
    return Results.Created($"/api/tickets/{created.Id}", created);
});

// Status codes
app.MapGet("/status/unauthorized", () => Results.Unauthorized());
app.MapGet("/status/forbidden", () => Results.StatusCode(403));
app.MapGet("/status/custom/418", () => Results.StatusCode(418));

// Redirects
app.MapGet("/redirect/old-tickets", () => Results.LocalRedirect("/api/tickets"));
app.MapGet("/redirect/ticket/{id:int}", (int id) => Results.RedirectToRoute("ticket-details", new { id }));

// File download
app.MapGet("/files/readme", (IWebHostEnvironment env) =>
{
    // Формируем полный путь к файлу относительно корня проекта
    var filePath = Path.Combine(env.ContentRootPath, "wwwroot", "files", "readme.txt");

    // Проверяем, существует ли файл (для безопасности и отладки)
    if (!File.Exists(filePath))
    {
        return Results.NotFound(new { message = $"File not found at: {filePath}" });
    }

    // Отдаем файл по полному пути
    return Results.File(filePath, "text/plain", "readme.txt");
});

// Throw exception
app.MapGet("/throw", _ => throw new InvalidOperationException("This is a test exception for error handling."));

// Error handlers
app.MapGet("/error/exception", () => Results.Problem("Internal Server Error", statusCode: 500));

app.MapGet("/error/status/{code:int}", (int code) =>
{
    var message = code switch
    {
        404 => "Resource not found",
        401 => "Unauthorized access",
        403 => "Access forbidden",
        _ => $"HTTP Error {code}"
    };
    return Results.Problem(message, statusCode: code);
});

app.Run();