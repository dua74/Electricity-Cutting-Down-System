namespace CuttingPortalApi.Models
{
    public class IgnoredIncident
    {
        public int Ignored_Incident_Key { get; set; }
        public int? Incident_ID { get; set; }
        public string? Problem_Type_Name { get; set; }
        public string? Network_Element_Name { get; set; }
        public int? Source_Channel_Key { get; set; }
        public DateTime? ActualCreatetDate { get; set; }
        public string? Reason { get; set; }
    }
}
