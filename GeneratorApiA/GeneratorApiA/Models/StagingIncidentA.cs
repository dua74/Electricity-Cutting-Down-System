using System.Text.Json.Serialization;

namespace GeneratorApiA.Models
{
   
    public class StagingIncidentA
    {
        [JsonPropertyName("incident_ID")]
        public int Incident_ID { get; set; }

        [JsonPropertyName("problem_Type_Name")]
        public string Problem_Type_Name { get; set; }

        [JsonPropertyName("cabin_Name")]
        public string Cabin_Name { get; set; }

        [JsonPropertyName("source_Channel_Key")]
        public int Source_Channel_Key { get; set; }

        [JsonPropertyName("actualCreatetDate")]
        public DateTime ActualCreatetDate { get; set; }

        [JsonPropertyName("actualEndDate")]
        public DateTime? ActualEndDate { get; set; }

        [JsonPropertyName("isPlanned")]
        public bool IsPlanned { get; set; }

        [JsonPropertyName("isGlobal")]
        public bool IsGlobal { get; set; }

        [JsonPropertyName("plannedStartDTS")] 
        public DateTime? PlannedStartDTS { get; set; }

        [JsonPropertyName("plannedEndDTS")]
        public DateTime? PlannedEndDTS { get; set; }

        [JsonPropertyName("isActive")]
        public bool IsActive { get; set; }
    }
}
