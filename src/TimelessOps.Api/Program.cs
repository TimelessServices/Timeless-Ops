using TimelessOps.Application;
using TimelessOps.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Layer DI
builder.Services.AddApplication();
builder.Services.AddInfrastructure(builder.Configuration);

// Auth (Identity uses cookies; for API testing this is fine)
builder.Services.AddAuthentication();
builder.Services.AddAuthorization();

var app = builder.Build();

if (app.Environment.IsDevelopment()) {
    app.UseSwagger();
    app.UseSwaggerUI();
    app.MapGet("/", () => Results.Redirect("/swagger"));
} else {
    app.UseHttpsRedirection();
}

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

// Tiny health endpoint
app.MapGet("/health", () => Results.Ok(new { ok = true }));

app.Run();