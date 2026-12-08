using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using servidor_dotnet.Datos;
using servidor_dotnet.Dtos;
using servidor_dotnet.Servicios;

WebApplicationBuilder builder = WebApplication.CreateBuilder(args);

// Configurar los controladores.
builder.Services.AddControllers();

// Configurar el formato de los errores de validación.
builder.Services.Configure<ApiBehaviorOptions>(opciones =>
{
    opciones.InvalidModelStateResponseFactory = contexto =>
    {
        return new BadRequestObjectResult(
            new RespuestaErrorDto(
                new ErrorDto(
                    "DATOS_INVALIDOS",
                    "Revise la información enviada."
                )
            )
        );
    };
});

// Conexión con SQL Server.
string cadena = builder.Configuration
    .GetConnectionString("InnovationHub")
    ?? throw new InvalidOperationException(
        "Falta configurar ConnectionStrings:InnovationHub."
    );

builder.Services.AddDbContext<InnovationHubContext>(
    opciones => opciones.UseSqlServer(cadena)
);

// Registrar los servicios.
builder.Services.AddScoped<AuthServicio>();
builder.Services.AddScoped<IniciativasServicio>();
builder.Services.AddScoped<SolicitudesServicio>();
builder.Services.AddScoped<ProyectosServicio>();

// Permitir las peticiones del cliente React.
builder.Services.AddCors(opciones =>
{
    opciones.AddPolicy("Cliente", politica =>
    {
        politica.WithOrigins("http://localhost:5173")
            .AllowAnyHeader()
            .AllowAnyMethod();
    });
});

// Configurar la autenticación JWT.
string claveJwt = builder.Configuration["Jwt:Clave"]
    ?? throw new InvalidOperationException(
        "Falta configurar Jwt:Clave."
    );

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(opciones =>
    {
        opciones.MapInboundClaims = false;

        opciones.TokenValidationParameters =
            new TokenValidationParameters
            {
                ValidateIssuerSigningKey = true,

                IssuerSigningKey = new SymmetricSecurityKey(
                    Encoding.UTF8.GetBytes(claveJwt)
                ),

                ValidateLifetime = true,
                ValidateIssuer = false,
                ValidateAudience = false
            };

        opciones.Events = new JwtBearerEvents
        {
            OnChallenge = async contexto =>
            {
                contexto.HandleResponse();
                contexto.Response.StatusCode = 401;

                await contexto.Response.WriteAsJsonAsync(
                    new RespuestaErrorDto(
                        new ErrorDto(
                            "NO_AUTENTICADO",
                            "Debe iniciar sesión."
                        )
                    )
                );
            },

            OnForbidden = async contexto =>
            {
                contexto.Response.StatusCode = 403;

                await contexto.Response.WriteAsJsonAsync(
                    new RespuestaErrorDto(
                        new ErrorDto(
                            "SIN_PERMISOS",
                            "No tiene permisos para realizar esta acción."
                        )
                    )
                );
            }
        };
    });

builder.Services.AddAuthorization();

WebApplication app = builder.Build();

// Manejar los errores internos del servidor.
app.UseExceptionHandler(error =>
{
    error.Run(async contexto =>
    {
        contexto.Response.StatusCode = 500;

        await contexto.Response.WriteAsJsonAsync(
            new RespuestaErrorDto(
                new ErrorDto(
                    "ERROR_INTERNO",
                    "Ocurrió un error interno en el servidor."
                )
            )
        );
    });
});

app.UseCors("Cliente");

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

app.Run();