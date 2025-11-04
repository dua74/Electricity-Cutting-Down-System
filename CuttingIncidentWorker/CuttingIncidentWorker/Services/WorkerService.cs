using CuttingIncidentWorker.Models;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using System;
using System.Net.Http;
using System.Net.Http.Json;
using System.Threading;
using System.Threading.Tasks;

namespace CuttingIncidentWorker.Services
{
    
    public class WorkerService : BackgroundService
    {
        private readonly ILogger<WorkerService> _logger;
        private readonly IHttpClientFactory _httpClientFactory;
        private readonly WorkerSettings _settings;
        private readonly GeneratorApiUrls _apiUrls;

     
        public WorkerService(
            ILogger<WorkerService> logger,
            IHttpClientFactory httpClientFactory,
            IOptions<WorkerSettings> settings,
            IOptions<GeneratorApiUrls> apiUrls) 
        {
            _logger = logger;
            _httpClientFactory = httpClientFactory;
            _settings = settings.Value;
            _apiUrls = apiUrls.Value;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("Cutting Incident Worker (Clean Code) is starting...");

            while (!stoppingToken.IsCancellationRequested)
            {
                _logger.LogInformation($"\n------------------\nStarting new cycle... {DateTime.Now}");
                try
                {
                    var client = _httpClientFactory.CreateClient();

                    _logger.LogInformation($"Calling Generator API A: {_apiUrls.SourceA}");
                    Task<StagingIncidentA?> taskA = client.GetFromJsonAsync<StagingIncidentA>(_apiUrls.SourceA, stoppingToken);

                    _logger.LogInformation($"Calling Generator API B: {_apiUrls.SourceB}");
                    Task<StagingIncidentB?> taskB = client.GetFromJsonAsync<StagingIncidentB>(_apiUrls.SourceB, stoppingToken);

                    await Task.WhenAll(taskA, taskB);

                    StagingIncidentA? incidentA = taskA.Result;
                    StagingIncidentB? incidentB = taskB.Result;

                 
                    using (SqlConnection conn = new SqlConnection(_settings.ConnectionString))
                    {
                        await conn.OpenAsync(stoppingToken);

                        if (incidentA != null)
                        {
                            await InsertIntoStagingA(conn, incidentA);
                            _logger.LogInformation($"Loaded Incident {incidentA.Incident_ID} (Source A) into Staging.");
                        }

                        if (incidentB != null)
                        {
                            await InsertIntoStagingB(conn, incidentB);
                            _logger.LogInformation($"Loaded Incident {incidentB.Incident_ID} (Source B) into Staging.");
                        }
                    }

                    using (SqlConnection conn = new SqlConnection(_settings.ConnectionString))
                    {
                        await conn.OpenAsync(stoppingToken);

                        await CallSp(conn, "SP_Create_Incident");
                        _logger.LogInformation("Called SP_Create_Incident.");

                        await CallSp(conn, "SP_Close_Incident");
                        _logger.LogInformation("Called SP_Close_Incident.");
                    }
                }
                catch (OperationCanceledException)
                {
                    _logger.LogWarning("Task was cancelled. Worker is stopping.");
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "An error occurred during the worker cycle.");
                }

                _logger.LogInformation($"Cycle complete. Waiting for {_settings.PollIntervalSeconds} seconds...");
                await Task.Delay(_settings.PollIntervalSeconds * 1000, stoppingToken);
            }
        }

        // --- Helper Functions to Insert into Staging DB ---

        private async Task InsertIntoStagingA(SqlConnection conn, StagingIncidentA incident)
        {
            string sql = @"INSERT INTO Stg_Cutting_A_Cabins 
                           (Incident_ID, Problem_Type_Name, Cabin_Name, Source_Channel_Key, ActualCreatetDate, ActualEndDate, IsPlanned, IsGlobal, PlannedStartDTS, PlannedEndDTS, IsActive)
                           VALUES 
                           (@Incident_ID, @Problem_Type_Name, @Cabin_Name, @Source_Channel_Key, @ActualCreatetDate, @ActualEndDate, @IsPlanned, @IsGlobal, @PlannedStartDTS, @PlannedEndDTS, @IsActive)";

            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@Incident_ID", incident.Incident_ID);
                cmd.Parameters.AddWithValue("@Problem_Type_Name", incident.Problem_Type_Name);
                cmd.Parameters.AddWithValue("@Cabin_Name", incident.Cabin_Name);
                cmd.Parameters.AddWithValue("@Source_Channel_Key", incident.Source_Channel_Key);
                cmd.Parameters.AddWithValue("@ActualCreatetDate", incident.ActualCreatetDate);
                cmd.Parameters.AddWithValue("@ActualEndDate", (object)incident.ActualEndDate ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@IsPlanned", incident.IsPlanned);
                cmd.Parameters.AddWithValue("@IsGlobal", incident.IsGlobal);
                cmd.Parameters.AddWithValue("@PlannedStartDTS", (object)incident.PlannedStartDTS ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@PlannedEndDTS", (object)incident.PlannedEndDTS ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@IsActive", incident.IsActive);
                await cmd.ExecuteNonQueryAsync();
            }
        }

        private async Task InsertIntoStagingB(SqlConnection conn, StagingIncidentB incident)
        {
            string sql = @"INSERT INTO Stg_Cutting_B_Cables 
                           (Incident_ID, Problem_Type_Name, Cable_Name, Source_Channel_Key, ActualCreatetDate, ActualEndDate, IsPlanned, IsGlobal, PlannedStartDTS, PlannedEndDTS, IsActive)
                           VALUES 
                           (@Incident_ID, @Problem_Type_Name, @Cable_Name, @Source_Channel_Key, @ActualCreatetDate, @ActualEndDate, @IsPlanned, @IsGlobal, @PlannedStartDTS, @PlannedEndDTS, @IsActive)";

            using (SqlCommand cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@Incident_ID", incident.Incident_ID);
                cmd.Parameters.AddWithValue("@Problem_Type_Name", incident.Problem_Type_Name);
                cmd.Parameters.AddWithValue("@Cable_Name", incident.Cable_Name);
                cmd.Parameters.AddWithValue("@Source_Channel_Key", incident.Source_Channel_Key);
                cmd.Parameters.AddWithValue("@ActualCreatetDate", incident.ActualCreatetDate);
                cmd.Parameters.AddWithValue("@ActualEndDate", (object)incident.ActualEndDate ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@IsPlanned", incident.IsPlanned);
                cmd.Parameters.AddWithValue("@IsGlobal", incident.IsGlobal);
                cmd.Parameters.AddWithValue("@PlannedStartDTS", (object)incident.PlannedStartDTS ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@PlannedEndDTS", (object)incident.PlannedEndDTS ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@IsActive", incident.IsActive);
                await cmd.ExecuteNonQueryAsync();
            }
        }

        // --- Helper Function to Call SPs ---

        private async Task CallSp(SqlConnection conn, string spName)
        {
            using (var spCmd = new SqlCommand(spName, conn) { CommandType = System.Data.CommandType.StoredProcedure })
            {
                spCmd.CommandTimeout = 120; // 2 minutes
                await spCmd.ExecuteNonQueryAsync();
            }
        }
    }
}

