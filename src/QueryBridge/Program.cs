using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using QueryBridge.Models;
using QueryBridge.Services;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

builder.Services.Configure<JwtOptions>(builder.Configuration.GetSection("Jwt"));
builder.Services.Configure<AppAuthOptions>(builder.Configuration.GetSection("AppAuth"));
builder.Services.Configure<DatabaseOptions>(builder.Configuration.GetSection("Database"));

var jwtOptions = builder.Configuration.GetSection("Jwt").Get<JwtOptions>() ?? new JwtOptions();
var appAuthOptions = builder.Configuration.GetSection("AppAuth").Get<AppAuthOptions>() ?? new AppAuthOptions();

static bool IsPlaceholder(string? value)
{
    if (string.IsNullOrWhiteSpace(value))
    {
        return true;
    }

    return value.Contains("change-me", StringComparison.OrdinalIgnoreCase);
}

if (IsPlaceholder(jwtOptions.SecretKey))
{
    throw new InvalidOperationException("Jwt:SecretKey must be configured with a strong secret value.");
}

if (IsPlaceholder(appAuthOptions.Username) || IsPlaceholder(appAuthOptions.Password))
{
    throw new InvalidOperationException("AppAuth credentials must be configured before the application starts.");
}

builder.Services.AddSingleton<JwtTokenService>();
builder.Services.AddSingleton<DbConnectionFactory>();
builder.Services.AddSingleton<SqlSafetyValidator>();
builder.Services.AddScoped<QueryExecutionService>();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Title = "QueryBridge",
        Version = "v1",
        Description = "Simple multi-database query bridge with JWT authentication."
    });

    var securityScheme = new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Enter a valid JWT bearer token.",
        Reference = new OpenApiReference
        {
            Type = ReferenceType.SecurityScheme,
            Id = JwtBearerDefaults.AuthenticationScheme
        }
    };

    options.AddSecurityDefinition(securityScheme.Reference.Id, securityScheme);
    options.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        { securityScheme, Array.Empty<string>() }
    });
});

var signingKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtOptions.SecretKey));

builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.RequireHttpsMetadata = false;
        options.SaveToken = true;
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = signingKey,
            ValidateIssuer = false,
            ValidateAudience = false,
            ValidateLifetime = true,
            ClockSkew = TimeSpan.Zero
        };
    });

builder.Services.AddAuthorization();

var app = builder.Build();

app.UseSwagger();
app.UseSwaggerUI();

app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();
app.MapGet("/", () => Results.Redirect("/swagger"));
app.MapControllers();

app.Run();