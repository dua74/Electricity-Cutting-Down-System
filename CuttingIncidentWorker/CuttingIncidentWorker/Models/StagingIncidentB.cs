using System.Text.Json.Serialization;

namespace CuttingIncidentWorker.Models
{
    // This model MUST match the JSON from GeneratorApiB
    public class StagingIncidentB
    {
        [JsonPropertyName("incident_ID")]
        public int Incident_ID { get; set; }

        [JsonPropertyName("problem_Type_Name")]
        public string Problem_Type_Name { get; set; } = string.Empty;

        [JsonPropertyName("cable_Name")] // The difference is here
        public string Cable_Name { get; set; } = string.Empty;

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

