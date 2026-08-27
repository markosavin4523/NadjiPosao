using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using NadjiPosao.API;
using NadjiPosao.API.Middleware;
using NadjiPosao.DataAcess;
using NadjiPosao.Domain;
using Scalar.AspNetCore;
using System.IdentityModel.Tokens.Jwt;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers()
    .ConfigureApiBehaviorOptions(options =>
    {
        options.SuppressModelStateInvalidFilter = true;
    });

AppSettings settings = new AppSettings();
builder.Configuration.Bind(settings);
builder.Services.AddHttpContextAccessor();


builder.Services.SetupApplication(settings);
builder.Services.AddAuthentication(options =>
{
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultSignInScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
}).AddJwtBearer(cfg =>
{
    cfg.RequireHttpsMetadata = false;
    cfg.SaveToken = true;
    cfg.TokenValidationParameters = new TokenValidationParameters
    {
        ValidIssuer = settings.JwtSettings.Issuer,
        ValidateIssuer = true,
        ValidAudience = "Any",
        ValidateAudience = true,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(settings.JwtSettings.SecretKey)),
        ValidateIssuerSigningKey = true,
        ValidateLifetime = true,
        ClockSkew = TimeSpan.Zero
    };
    cfg.Events.OnTokenValidated = context =>
    {
        var dbContext = context.HttpContext.RequestServices.GetRequiredService<NadjiPosaoDbContext>();
        var token = context.HttpContext.Request.Headers["Authorization"].ToString().Split(" ")[1];
        var tokenObj = new JwtSecurityTokenHandler().ReadJwtToken(token);

        var tokenId = tokenObj.Claims.FirstOrDefault(x => x.Type == "TokenId").Value;

        AuthToken dbToken = dbContext.AuthTokens.FirstOrDefault(x => x.TokenId == tokenId);

        if (dbToken == null || dbToken.InvalidatedAt.HasValue)
        {
            context.Fail("Unauthorized");
        }

        return Task.CompletedTask;
    };

});
builder.Services.AddOpenApi();

builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowReactApp", policy =>
    {
        policy.WithOrigins("http://localhost:3000") // Dozvoljava tvoj React app
              .AllowAnyMethod()                    // Dozvoljava GET, POST, PUT, DELETE...
              .AllowAnyHeader();                   // Dozvoljava Content-Type, x-api-key, Authorization itd.
    });
});

var app = builder.Build();


app.UseCors("AllowReactApp");
app.UseStaticFiles();

var config = app.Services.GetService<AppSettings>();


if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseMiddleware<GlobalExceptionHandlingMiddleware>();
app.UseMiddleware<ApiKeyAuthorizationMiddleware>();

app.UseAuthorization();

app.MapControllers();

app.Run();
