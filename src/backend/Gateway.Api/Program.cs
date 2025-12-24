using Ocelot.DependencyInjection;
using Ocelot.Middleware;

var builder = WebApplication.CreateBuilder(args);

builder.Configuration
    .SetBasePath(builder.Environment.ContentRootPath)
    .AddJsonFile("appsettings.json", optional: false, reloadOnChange: true)
    .AddJsonFile($"appsettings.{builder.Environment.EnvironmentName}.json", optional: true)
    .AddJsonFile("ocelot.json", optional: false, reloadOnChange: true)
    .AddJsonFile("ocelot.swagger.json", optional: true, reloadOnChange: true)
    .AddEnvironmentVariables();

builder.Services.AddSwaggerForOcelot(builder.Configuration);
builder.Services.AddEndpointsApiExplorer();

builder.Services.AddCors(options =>
{
    options.AddPolicy("GatewayCors", policy =>
    {
        policy.WithOrigins(
                "http://localhost:3000",
                "http://127.0.0.1:3000",
                "http://0.0.0.0:3000",
                "http://frontend:3000",
                "http://host.docker.internal:3000")
              .AllowAnyMethod()
              .AllowAnyHeader()
              .AllowCredentials()
              .SetPreflightMaxAge(TimeSpan.FromMinutes(10));
    });
});

builder.Services.AddOcelot(builder.Configuration);

builder.Services.AddHttpClient();
builder.Services.AddControllers();
builder.Services.AddHealthChecks();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseDeveloperExceptionPage();
}

app.UseCors("GatewayCors");

app.UseHttpsRedirection();

app.UseSwagger();

app.UseSwaggerForOcelotUI(opt =>
{
    opt.PathToSwaggerGenerator = "/swagger/docs";
});

app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/docs", "All Services (Aggregated)");
    c.SwaggerEndpoint("/swagger/orders/swagger.json", "Orders Service");
    c.SwaggerEndpoint("/swagger/payments/swagger.json", "Payments Service");
    c.RoutePrefix = "swagger";
    c.DocumentTitle = "Микросервисная система интернет-магазина";
});

app.MapHealthChecks("/health");


await app.UseOcelot();

await app.RunAsync();