using Application.Interfaces;

using Infrastructure.CsxRest;
using Infrastructure.Logging;

using Infrastructure.Soap;
using Test_Project_REST_API.Middleware;
using Workers;

var builder = WebApplication.CreateBuilder(args);

// Services
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Persistence
builder.Services.AddDbContext<CrxDbContext>(opt =>
    opt.UseSqlite(builder.Configuration.GetConnectionString("CrxDb") ?? "Data Source=crx.db"));

// Application
builder.Services.AddScoped<IPhoneOperationService, PhoneOperationService>();

/*
// Infrastructure clients
builder.Services.AddHttpClient<ICsxClient, CsxClient>(client =>
{
    client.BaseAddress = new Uri(builder.Configuration["Csx:BaseUrl"] ?? "https://vendor-csx.example/");
    client.Timeout = TimeSpan.FromSeconds(10);
});
*/
builder.Services.AddScoped<ISo2Dispatcher, So2Dispatcher>();

// Background workers
builder.Services.AddHostedService<CsxPollerHostedService>();
builder.Services.AddHostedService<OutboxWorker>();

// For smoke testing
builder.Services.AddScoped<ICsxClient, MockCsxClient>();

// Logging
builder.Logging.AddJsonFileLogging(builder.Configuration);

var app = builder.Build();

app.UseMiddleware<CorrelationIdMiddleware>();

app.UseSwagger();
app.UseSwaggerUI();
app.MapControllers();

using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<CrxDbContext>();
    db.Database.Migrate();
}

app.Run();
