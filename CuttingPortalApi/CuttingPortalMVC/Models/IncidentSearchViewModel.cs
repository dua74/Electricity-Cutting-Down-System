namespace CuttingPortalMVC.Models
{
    public class IncidentSearchViewModel
    {
        public List<int>? NetworkElementKeys { get; set; }
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
        public int? ProblemTypeKey { get; set; }
    }
}
