namespace CuttingPortalApi.Models
{
    public class IncidentSearchRequest
    {
      
        public List<int>? NetworkElementKeys { get; set; }

      
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }

   
        public int? ProblemTypeKey { get; set; }

    
}
}
