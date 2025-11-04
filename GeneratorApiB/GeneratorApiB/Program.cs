using GeneratorApiB.Endpoints;
using GeneratorApiB.Services;


var builder = WebApplication.CreateBuilder(args);


builder.Services.AddSingleton<IIncidentGeneratorService, IncidentGeneratorService>();

var app = builder.Build();


app.MapGeneratorEndpoints();

app.Run();

