namespace CuttingPortalApi.Models
{
    public class AddManualIncidentRequest
    {
        public int Incident_ID { get; set; }
        public int Network_Element_Key { get; set; }
        public int Cutting_Down_Problem_Type_Key { get; set; }
        public DateTime ActualCreatetDate { get; set; }
        public bool IsPlanned { get; set; }
        public bool IsActive { get; set; }
       
    }
}
