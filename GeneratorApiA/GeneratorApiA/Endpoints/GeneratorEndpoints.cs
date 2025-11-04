using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using GeneratorApiA.Services;

namespace GeneratorApiA.Endpoints
{
    
    public static class GeneratorEndpoints
    {
        public static void MapGeneratorEndpoints(this WebApplication app)
        {
            app.MapGet("/generate-incident-a", (IIncidentGeneratorService generator) =>
            {
                
                var incident = generator.GenerateIncident();

                return Results.Ok(incident);
            });
        }
    }
}

