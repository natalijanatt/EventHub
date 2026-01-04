using EventHub.Api.App.Common;
using EventHub.Api.App.Data;
using EventHub.Api.App.Repositories.Attendees;
using EventHub.Api.App.Repositories.Events;
using EventHub.Api.App.Repositories.Reservations;
using EventHub.Api.App.Repositories.Venues;
using EventHub.Api.App.Routes;
using EventHub.Api.App.Services.Attendees;
using EventHub.Api.App.Services.Events;
using EventHub.Api.App.Services.Reservations;
using EventHub.Api.App.Services.Venues;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;


var builder = WebApplication.CreateBuilder(args);

// DB
builder.Services.AddDbContext<AppDbContext>(opt =>
    opt.UseSqlite(builder.Configuration.GetConnectionString("Default")));

// Repos
builder.Services.AddScoped<IVenueRepository, VenueRepository>();
builder.Services.AddScoped<IEventRepository, EventRepository>();
builder.Services.AddScoped<IAttendeeRepository, AttendeeRepository>();
builder.Services.AddScoped<IReservationRepository, ReservationRepository>();

// Services
builder.Services.AddScoped<IVenueService, VenueService>();
builder.Services.AddScoped<IEventService, EventService>();
builder.Services.AddScoped<IAttendeeService, AttendeeService>();
builder.Services.AddScoped<IReservationService, ReservationService>();

// Controllers as plain classes
builder.Services.AddScoped<EventHub.Api.App.Controllers.Venues.VenuesController>();
builder.Services.AddScoped<EventHub.Api.App.Controllers.Events.EventsController>();
builder.Services.AddScoped<EventHub.Api.App.Controllers.Attendees.AttendeesController>();
builder.Services.AddScoped<EventHub.Api.App.Controllers.Reservations.ReservationsController>();

// Auth
builder.Services.AddScoped<EventHub.Api.App.Controllers.Auth.AuthController>();
builder.Services.AddScoped<EventHub.Api.App.Repositories.Users.IUserRepository, EventHub.Api.App.Repositories.Users.UserRepository>();
builder.Services.AddScoped<EventHub.Api.App.Services.Auth.IJwtTokenService, EventHub.Api.App.Services.Auth.JwtTokenService>();
builder.Services.AddScoped<EventHub.Api.App.Services.Auth.IAuthService, EventHub.Api.App.Services.Auth.AuthService>();

JwtSecurityTokenHandler.DefaultInboundClaimTypeMap.Clear();

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        var issuer = builder.Configuration["Jwt:Issuer"]!;
        var audience = builder.Configuration["Jwt:Audience"]!;
        var key = builder.Configuration["Jwt:Key"]!;

        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidIssuer = issuer,

            ValidateAudience = true,
            ValidAudience = audience,

            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key)),

            ValidateLifetime = true,
            ClockSkew = TimeSpan.FromSeconds(30),

            NameClaimType = ClaimTypes.NameIdentifier // mapira sub u NameIdentifier ako je pravilno
        };
    });

builder.Services.AddAuthorization();


builder.Services.AddEndpointsApiExplorer();
// builder.Services.AddSwaggerGen();

var app = builder.Build();

app.UseMiddleware<ErrorHandlingMiddleware>();

app.UseAuthentication();
app.UseAuthorization();

if (app.Environment.IsDevelopment())
{
    // app.UseSwagger();
    // app.UseSwaggerUI();
}

RouteRegistrar.MapAll(app);

app.Run();
