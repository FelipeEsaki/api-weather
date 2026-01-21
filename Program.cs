using Weather.Api.Exceptions;
using Weather.Api.Interfaces;
using Weather.Api.Services;
using Microsoft.EntityFrameworkCore;
using Weather.Api.Data;
using Weather.Api.Data.Entities;
using Weather.Api.Dtos;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.OpenApi;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddOpenApi();
builder.Services.AddHttpClient<IWeatherService, WeatherService>();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("Default")));
builder.Services.AddScoped<IFavoriteCityService, FavoriteCityService>();
builder.Services.AddScoped<JwtTokenService>();
builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        var key = builder.Configuration["Jwt:Key"]!;
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,

            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidAudience = builder.Configuration["Jwt:Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key))
        };
    });

builder.Services.AddAuthorization();
builder.Services.AddCors(options =>
{
    options.AddPolicy("Frontend", policy =>
    {
        policy
            .WithOrigins("http://localhost:4200", "https://localhost:4200")
            .AllowAnyHeader()
            .AllowAnyMethod()
            .AllowCredentials();
    });
});


var app = builder.Build();

app.UseCors("Frontend");

app.UseAuthentication();
app.UseAuthorization();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

// Recupera o userId
static Guid GetUserId(HttpContext http)
{
    var sub =
        http.User.FindFirstValue(JwtRegisteredClaimNames.Sub) ??
        http.User.FindFirstValue(ClaimTypes.NameIdentifier);

    if (string.IsNullOrWhiteSpace(sub))
        throw new UnauthorizedAccessException("Token inválido");

    return Guid.Parse(sub);
}

// Endpoints para recuperar previsão do tempo
app.MapGet("/weather/city", async (string city, IWeatherService WeatherService) =>
{
    try
    {
        var result = await WeatherService.GetCurrentWeatherByCityAsync(city);
        return Results.Ok(result);
    }
    catch (WeatherNotFoundException exception)
    {
        return Results.NotFound(new
        {
            message = exception.Message
        });
    }
    catch (ExternalWeatherServiceException)
    {
        return Results.StatusCode(503);
    }
    catch (Exception)
    {
        return Results.StatusCode(500);
    }
}).WithName("GetWeatherByCity");

app.MapGet("/weather/coords", async (double lat, double lon, IWeatherService WeatherService) =>
{
    try
    {
        var result = await WeatherService.GetCurrentWeatherByCoordsAsync(lat, lon);
        return Results.Ok(result);
    }
    catch (WeatherNotFoundException exception)
    {
        return Results.NotFound(new
        {
            message = exception.Message
        });
    }
    catch (ExternalWeatherServiceException)
    {
        return Results.StatusCode(503);
    }
    catch (Exception)
    {
        return Results.StatusCode(500);
    }
}).WithName("GetWeatherByCoords");

// Endpoints para gerencia favoritos
app.MapPost("/favorites", async (HttpContext http, FavoriteCreateRequestDto body, IFavoriteCityService service) =>
{
    var userId = GetUserId(http);
    
    var result = await service.AddAsync(userId, body.Name);
    return Results.Created($"/favorites/{result.Id}", result);
}).RequireAuthorization();

app.MapGet("/favorites", async (HttpContext http, IFavoriteCityService service) =>
{
    var userId = GetUserId(http);

    var result = await service.ListAsync(userId);
    return Results.Ok(result);
})
.RequireAuthorization();

app.MapDelete("/favorites/{id:int}", async (HttpContext http, int id, IFavoriteCityService service) =>
{
    var userId = GetUserId(http);

    await service.DeleteAsync(userId, id);
    return Results.NoContent();
}).RequireAuthorization();

// Endpoints de autenticação
app.MapPost("/auth/register", async (
    RegisterRequestDto req,
    AppDbContext db,
    JwtTokenService jwt
) =>
{
    var email = req.Email.Trim().ToLowerInvariant();

    if (string.IsNullOrWhiteSpace(req.Password) || req.Password.Length < 6)
        return Results.BadRequest(new { message = "Senha deve ter pelo menos 6 caracteres" });

    var exists = await db.Users.AnyAsync(x => x.Email == email);
    if (exists)
        return Results.Conflict(new { message = "Email já cadastrado" });

    var user = new User
    {
        Id = Guid.NewGuid(),
        Email = email
    };

    var hasher = new PasswordHasher<User>();
    user.PasswordHash = hasher.HashPassword(user, req.Password);

    db.Users.Add(user);
    await db.SaveChangesAsync();

    var favorites = await db.FavoriteCities
    .Where(f => f.UserId == user.Id)
    .OrderBy(f => f.Name)
    .Select(f => new FavoriteResponseDto(
        f.Id,
        f.Name
    ))
    .ToListAsync();

    var token = jwt.CreateToken(user);
    return Results.Created($"/users/{user.Id}", new AuthResponseDto(token, favorites));
});

app.MapPost("/auth/login", async (
    LoginRequestDto req,
    AppDbContext db,
    JwtTokenService jwt
) =>
{
    var email = req.Email.Trim().ToLowerInvariant();

    var user = await db.Users.FirstOrDefaultAsync(x => x.Email == email);
    if (user is null)
        return Results.Unauthorized();

    var hasher = new PasswordHasher<User>();
    var result = hasher.VerifyHashedPassword(user, user.PasswordHash, req.Password);

    if (result == PasswordVerificationResult.Failed)
        return Results.Unauthorized();
    
    var favorites = await db.FavoriteCities
    .Where(f => f.UserId == user.Id)
    .OrderBy(f => f.Name)
    .Select(f => new FavoriteResponseDto(
        f.Id,
        f.Name
    ))
    .ToListAsync();

    var token = jwt.CreateToken(user);
    return Results.Ok(new AuthResponseDto(token, favorites));
});

app.Run();

internal class OpenApiReference
{
    public ReferenceType Type { get; set; }
    public string Id { get; set; }
}
