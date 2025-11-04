using GeneratorApiB.Models;
using System;
using System.Collections.Generic;

namespace GeneratorApiB.Services
{
    public interface IIncidentGeneratorService
    {
     
        StagingIncidentB GenerateIncident();
    }

    
    public class IncidentGeneratorService : IIncidentGeneratorService
    {
        private readonly Random _random = new Random();

        // Sample data to pick from
        private readonly List<string> _problemTypes = new List<string>
        {
            "حريق", "ضغط عالى", "استهلاك عالى", "تلف عداد", "كابل مقطوع"
        };
        private readonly List<string> _cables = new List<string>
        {
            "Cbl 1 (ch-1-1)", "ch-1-2", "ch-1-3" 
        };

      
        public StagingIncidentB GenerateIncident()
        {
            bool isClosed = _random.Next(0, 4) == 0; 

            return new StagingIncidentB
            {
                Incident_ID = _random.Next(10000, 500000),
                Problem_Type_Name = _problemTypes[_random.Next(_problemTypes.Count)],
                Cable_Name = _cables[_random.Next(_cables.Count)], // Generates Cable name
                Source_Channel_Key = 2, 
                ActualCreatetDate = DateTime.Now.AddDays(-_random.Next(1, 30)),
                ActualEndDate = isClosed ? DateTime.Now : null,
                IsPlanned = false,
                IsGlobal = false,
                PlannedStartDTS = null,
                PlannedEndDTS = null,
                IsActive = !isClosed
            };
        }
    }
}

