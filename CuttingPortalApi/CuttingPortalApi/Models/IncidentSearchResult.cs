namespace CuttingPortalApi.Models
{
    public class IncidentSearchResult
    {

        public int Cutting_Down_Key { get; set; }
        public int Cutting_Down_Incident_ID { get; set; }
        public int Channel_Key { get; set; }
        public DateTime ActualCreatetDate { get; set; }
        public DateTime? ActualEndDate { get; set; }
        public bool IsActive { get; set; }

        public string? Problem_Type_Name { get; set; }
        public string? Network_Element_Name { get; set; } 

        public int ImpactedCustomers { get; set; }
    

}
}
