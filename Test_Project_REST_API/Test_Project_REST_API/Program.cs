using Application.Interfaces;
using Application.Services;
using Infrastructure.Logging;
using Infrastructure.Persistence;
using Infrastructure.Security;
using Infrastructure.Soap;
using Infrastructure.CsxRest;
using Microsoft.EntityFrameworkCore;
using Workers;

var builder = WebApplication.CreateBuilder(args);

// Controllers & Swagger
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// DbContext (only BusinessLogs, schema crx_data)
builder.Services.AddDbContext<CrxDbContext>(opt =>
    opt.UseSqlite(builder.Configuration.GetConnectionString("CrxDb") ?? "Data Source=crx.db"));

// Application services
builder.Services.AddScoped<IPhoneOperationService, PhoneOperationService>();

// Security: LDAP + JWT
builder.Services.AddScoped<ILdapAuthService, LdapAuthService>();
builder.Services.AddScoped<ITokenService, TokenService>();

// SO2 Dispatcher
builder.Services.AddScoped<ISo2Dispatcher, So2Dispatcher>();
builder.Services.AddHttpClient();

// CSX REST client with BaseUrl + Accept header
builder.Services.AddHttpClient<ICsxClient, CsxClient>(client =>
{
    var baseUrl = builder.Configuration["Csx:BaseUrl"] ?? throw new InvalidOperationException("Csx:BaseUrl not configured");
    client.BaseAddress = new Uri(baseUrl);
    client.DefaultRequestHeaders.Accept.Clear();
    client.DefaultRequestHeaders.Accept.Add(new System.Net.Http.Headers.MediaTypeWithQualityHeaderValue("application/json"));
});

// Background poller to fetch CSX operations
builder.Services.AddHostedService<CsxPollerHostedService>();

// Logging (file + console)
builder.Logging.AddJsonFileLogging(builder.Configuration);

var app = builder.Build();

// Correlation & JWT middleware
app.UseMiddleware<Web.Middleware.CorrelationIdMiddleware>();
app.UseMiddleware<Web.Middleware.JwtAuthMiddleware>();

// Swagger
app.UseSwagger();
app.UseSwaggerUI();

app.MapControllers();

// Ensure DB ready
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<CrxDbContext>();
    db.Database.Migrate();
}

app.Run();
