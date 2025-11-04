using System.Data;
using System.Text;
using CuttingPortalApi.Models;
using Dapper;

namespace CuttingPortalApi.Repositories
{
    public class IncidentRepository : IIncidentRepository
    {
        private readonly IDbConnection _db;

    
        public IncidentRepository(IDbConnection db)
        {
            _db = db;
        }

        
        public async Task<IEnumerable<IgnoredIncident>> GetIgnoredIncidentsAsync()
        {
            var sql = "SELECT * FROM Cutting_Down_Ignored";
            return await _db.QueryAsync<IgnoredIncident>(sql);
        }

        
        public async Task DeleteIgnoredIncidentAsync(int id)
        {
            var sql = "DELETE FROM Cutting_Down_Ignored WHERE Ignored_Incident_Key = @Id";
            await _db.ExecuteAsync(sql, new { Id = id });
        }


        public async Task AddManualIncidentAsync(AddManualIncidentRequest request, int manualUserKey)
        {
            var sql = @"
                INSERT INTO Cutting_Down_Header 
                (
                    Cutting_Down_Incident_ID, 
                    Network_Element_Key, 
                    Cutting_Down_Problem_Type_Key, 
                    CreateSystemUserID, 
                    ActualCreatetDate, 
                    SynchCreateDate, 
                    IsPlanned,
                    IsActive
                )
                VALUES 
                (
                    @Incident_ID, 
                    @Network_Element_Key, 
                    @Cutting_Down_Problem_Type_Key, 
                    @ManualUserKey, 
                    @ActualCreatetDate, 
                    GETDATE(), 
                    @IsPlanned,
                    @IsActive
                )";

            await _db.ExecuteAsync(sql, new
            {
                request.Incident_ID,
                request.Network_Element_Key,
                request.Cutting_Down_Problem_Type_Key,
                ManualUserKey = manualUserKey, 
                request.ActualCreatetDate,
                request.IsPlanned,
                request.IsActive
            });
        }


        public async Task<IEnumerable<IncidentSearchResult>> SearchIncidentsAsync(IncidentSearchRequest request)
        {
           
            var sqlBuilder = new StringBuilder();
            sqlBuilder.Append(@"
                SELECT 
                    h.Cutting_Down_Key, 
                    h.Cutting_Down_Incident_ID, 
                    h.Channel_Key,
                    h.ActualCreatetDate, 
                    h.ActualEndDate, 
                    h.IsActive, 
                    p.problem_Type_Name, 
                    ne.Network_Element_Name,
                    -- بننادي الـ Function اللي عملناها عشان تحسب عدد المتأثرين
                    dbo.fn_GetEffectedCustomers(h.Network_Element_Key) AS ImpactedCustomers 
                FROM Cutting_Down_Header h
                LEFT JOIN Problem_Type p ON h.Cutting_Down_Problem_Type_Key = p.Problem_Type_Key
                LEFT JOIN Network_Element ne ON h.Network_Element_Key = ne.Network_Element_Key
                WHERE 1=1 
            ");

            var parameters = new DynamicParameters();

           
            if (request.NetworkElementKeys != null && request.NetworkElementKeys.Any())
            {
                
                sqlBuilder.Append(" AND h.Network_Element_Key IN @NetworkElementKeys ");
                parameters.Add("NetworkElementKeys", request.NetworkElementKeys);
            }

        
            if (request.FromDate.HasValue)
            {
                sqlBuilder.Append(" AND h.ActualCreatetDate >= @FromDate ");
                parameters.Add("FromDate", request.FromDate.Value);
            }

            if (request.ToDate.HasValue)
            {
                sqlBuilder.Append(" AND h.ActualCreatetDate < @ToDate ");
                parameters.Add("ToDate", request.ToDate.Value.AddDays(1));
            }

            if (request.ProblemTypeKey.HasValue)
            {
                sqlBuilder.Append(" AND h.Cutting_Down_Problem_Type_Key = @ProblemTypeKey ");
                parameters.Add("ProblemTypeKey", request.ProblemTypeKey.Value);
            }

            var results = await _db.QueryAsync<IncidentSearchResult>(
                sqlBuilder.ToString(),
                parameters
            );

            return results;
        }
    

}
}
