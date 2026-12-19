using MediFast.API.Data;
using MediFast.API.Filters;
using MediFast.API.Interfaces;
using MediFast.API.Options;
using MediFast.API.Middleware;
using MediFast.API.Repositories;
using MediFast.API.Services;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// Convierte los THROW 50xxx de los procedimientos en respuestas 400
builder.Services.AddControllers(options => options.Filters.Add<SqlNegocioExceptionFilter>());
builder.Services.AddHttpContextAccessor();

// La clave viene de los secretos de usuario (en desarrollo, de appsettings.Development.json)
var jwtKey = builder.Configuration["Jwt:Key"];
if (string.IsNullOrWhiteSpace(jwtKey) || jwtKey.Length < 32)
    throw new InvalidOperationException("Falta configurar Jwt:Key (mínimo 32 caracteres) en secretos de usuario o variables de entorno.");

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidAudience = builder.Configuration["Jwt:Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey)),
            ClockSkew = TimeSpan.FromMinutes(1)
        };
    });

builder.Services.AddAuthorization();

// Repositorios
builder.Services.AddSingleton<ISqlConnectionFactory, SqlConnectionFactory>();
builder.Services.AddScoped<IUsuarioRepository, UsuarioRepository>();
builder.Services.AddScoped<ICatalogoRepository, CatalogoRepository>();
builder.Services.AddScoped<ICitaRepository, CitaRepository>();
builder.Services.AddScoped<IErrorLogRepository, ErrorLogRepository>();
builder.Services.AddScoped<INotificacionRepository, NotificacionRepository>();
builder.Services.AddScoped<IAdminRepository, AdminRepository>();
builder.Services.AddScoped<IMedicoRepository, MedicoRepository>();

// Servicios
builder.Services.AddScoped<IJwtService, JwtService>();
builder.Services.Configure<CorreoOptions>(builder.Configuration.GetSection(CorreoOptions.Seccion));
builder.Services.AddSingleton<IPlantillaCorreoService, PlantillaCorreoService>();
builder.Services.AddScoped<IEmailService, EmailService>();
builder.Services.AddScoped<INotificacionService, NotificacionService>();
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<ICitaService, CitaService>();
builder.Services.AddScoped<IMedicoAgendaService, MedicoAgendaService>();

// Recordatorios de cita por correo
builder.Services.Configure<RecordatorioOptions>(builder.Configuration.GetSection(RecordatorioOptions.Seccion));
builder.Services.AddHostedService<RecordatorioCitasService>();

var app = builder.Build();

app.UseMiddleware<TiempoRespuestaMiddleware>();
app.UseMiddleware<ErrorLoggingMiddleware>();

// En desarrollo se usa HTTP para que la Web se conecte más fácil
if (!app.Environment.IsDevelopment())
{
    app.UseHttpsRedirection();
    app.UseHsts();
}

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();
app.MapGet("/", () => Results.Ok(new { aplicacion = "MediFast API", estado = "Activa" }));

app.Run();
