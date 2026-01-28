using ComplianceNavigator.Api.Agents;
using ComplianceNavigator.Api.Services;

var builder = WebApplication.CreateBuilder(args);

// Add services
builder.Services.AddScoped<ComplianceAgent>();
builder.Services.AddSingleton<AuditLogService>();

builder.Services.AddControllers();
builder.Services.AddSingleton<ComplianceRuleService>();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowAll",
        policy => policy.AllowAnyOrigin()
                        .AllowAnyHeader()
                        .AllowAnyMethod());
});


var app = builder.Build();

// Enable Swagger
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

//app.UseHttpsRedirection();
app.UseRouting();
app.UseCors("AllowAll");
app.UseAuthorization();

app.MapControllers();

app.Run();
