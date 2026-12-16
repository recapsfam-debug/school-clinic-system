using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using SchoolClinicSystem.Data;
using SchoolClinicSystem.Models;

var builder = WebApplication.CreateBuilder(args);
var port = Environment.GetEnvironmentVariable("PORT") ?? "10000";
builder.WebHost.UseUrls($"http://0.0.0.0:{port}");
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
	.AddCookie(options =>
	{
		options.Cookie.Name = "school-clinic-session";
		options.Cookie.HttpOnly = true;
		options.Cookie.SameSite = SameSiteMode.Lax;
		options.Cookie.SecurePolicy = builder.Environment.IsDevelopment()
			? CookieSecurePolicy.SameAsRequest
			: CookieSecurePolicy.Always;
		options.ExpireTimeSpan = TimeSpan.FromHours(8);
		options.SlidingExpiration = true;
		options.Events.OnRedirectToLogin = context =>
		{
			context.Response.StatusCode = StatusCodes.Status401Unauthorized;
			return Task.CompletedTask;
		};
		options.Events.OnRedirectToAccessDenied = context =>
		{
			context.Response.StatusCode = StatusCodes.Status403Forbidden;
			return Task.CompletedTask;
		};
	});
builder.Services.AddAuthorization();
builder.Services.AddSingleton(ClinicStore.Create(builder.Environment.ContentRootPath));

var app = builder.Build();
var store = app.Services.GetRequiredService<ClinicStore>();
await store.InitializeAsync();

app.UseForwardedHeaders();
app.UseDefaultFiles();
app.UseStaticFiles();
app.UseAuthentication();
app.UseAuthorization();

app.MapGet("/api/health", () => Results.Ok(new { ok = true })).AllowAnonymous();
app.MapPost("/api/login", async (LoginRequest request, HttpContext context) =>
{
	var username = Environment.GetEnvironmentVariable("CLINIC_ADMIN_USERNAME") ?? "admin";
	var password = Environment.GetEnvironmentVariable("CLINIC_ADMIN_PASSWORD");
	if (string.IsNullOrEmpty(password))
		return Results.Problem("Clinic admin password is not configured.", statusCode: StatusCodes.Status503ServiceUnavailable);
	if (!FixedTimeEquals(request.Username, username) || !FixedTimeEquals(request.Password, password))
		return Results.Unauthorized();

	var displayName = Environment.GetEnvironmentVariable("CLINIC_ADMIN_NAME") ?? "Clinic Admin";
	var identity = new ClaimsIdentity(
		[new Claim(ClaimTypes.Name, username), new Claim("displayName", displayName)],
		CookieAuthenticationDefaults.AuthenticationScheme);
	await context.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(identity));
	return Results.Ok(new { username, displayName });
}).AllowAnonymous();

var api = app.MapGroup("/api").RequireAuthorization();
api.MapPost("/logout", async (HttpContext context) =>
{
	await context.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
	return Results.Ok(new { ok = true });
});
api.MapGet("/session", (ClaimsPrincipal user) => Results.Ok(new
{
	username = user.Identity?.Name,
	displayName = user.FindFirstValue("displayName") ?? "Clinic Admin"
}));
api.MapGet("/dashboard", async (DateOnly? date) => Results.Ok(await store.GetDashboardAsync(date ?? DateOnly.FromDateTime(DateTime.Today))));
api.MapGet("/patients", async (string? search, DateOnly? date) => Results.Ok(await store.GetPatientsAsync(search, date)));
api.MapPost("/patients", async (Patient patient) => await SavePatientAsync(patient, 0));
api.MapPut("/patients/{id:int}", async (int id, Patient patient) => await SavePatientAsync(patient, id));
api.MapDelete("/patients/{id:int}", async (int id) =>
	await store.DeletePatientAsync(id) ? Results.NoContent() : Results.NotFound());
api.MapGet("/medicines", async () => Results.Ok(await store.GetMedicinesAsync()));
api.MapPost("/medicines", async (MedicineRequest request) =>
{
	if (string.IsNullOrWhiteSpace(request.Name) || request.Name.Trim().Length > 120 || request.Stock < 0)
		return Results.BadRequest(new { error = "Enter a medicine name and a non-negative stock amount." });
	return await store.AddMedicineAsync(request.Name.Trim(), request.Stock)
		? Results.Ok(new { ok = true })
		: Results.Conflict(new { error = "That medicine already exists." });
});
api.MapPost("/medicines/{name}/stock", async (string name, StockRequest request) =>
{
	if (request.Quantity < 0)
		return Results.BadRequest(new { error = "Quantity cannot be negative." });
	return await store.AddStockAsync(name, request.Quantity) ? Results.Ok(new { ok = true }) : Results.NotFound();
});

app.Run();

async Task<IResult> SavePatientAsync(Patient patient, int routeId)
{
	var error = ValidatePatient(patient);
	if (error is not null)
		return Results.BadRequest(new { error });
	if (routeId > 0)
		patient.Id = routeId;
	try
	{
		var saved = await store.SavePatientAsync(patient);
		return saved ? Results.Ok(new { ok = true }) : Results.NotFound();
	}
	catch (InvalidOperationException exception)
	{
		return Results.BadRequest(new { error = exception.Message });
	}
}

static bool FixedTimeEquals(string supplied, string expected)
{
	var suppliedBytes = Encoding.UTF8.GetBytes(supplied ?? string.Empty);
	var expectedBytes = Encoding.UTF8.GetBytes(expected);
	return suppliedBytes.Length == expectedBytes.Length && CryptographicOperations.FixedTimeEquals(suppliedBytes, expectedBytes);
}

static string? ValidatePatient(Patient patient)
{
	if (string.IsNullOrWhiteSpace(patient.PatientName)) return "Patient name is required.";
	if (patient.Age is < 0 or > 130) return "Age must be between 0 and 130.";
	if (string.IsNullOrWhiteSpace(patient.ChiefComplaint)) return "Reason for visit is required.";
	if (string.IsNullOrWhiteSpace(patient.VisitTime)) return "Visit time is required.";
	if (string.IsNullOrWhiteSpace(patient.AttendedBy)) return "Attended by is required.";
	return null;
}

public sealed record LoginRequest(string Username, string Password);
public sealed record MedicineRequest(string Name, int Stock);
public sealed record StockRequest(int Quantity);
