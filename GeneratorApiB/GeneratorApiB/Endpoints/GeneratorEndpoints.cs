using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using GeneratorApiB.Services;

namespace GeneratorApiB.Endpoints
{
    // This is the "Controller" or "Endpoint"
    public static class GeneratorEndpoints
    {
        public static void MapGeneratorEndpoints(this WebApplication app)
        {
            // The path is different: "/generate-incident-b"
            app.MapGet("/generate-incident-b", (IIncidentGeneratorService generator) =>
            {
                // 1. We "ask" the service to do the logic
                var incident = generator.GenerateIncident();

                // 2. We just return the result
                return Results.Ok(incident);
            });
        }
    }
}

