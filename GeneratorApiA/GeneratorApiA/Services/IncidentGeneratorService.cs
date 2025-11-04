using GeneratorApiA.Models;
using System;
using System.Collections.Generic;

namespace GeneratorApiA.Services
{
 
    public interface IIncidentGeneratorService
    {
        StagingIncidentA GenerateIncident();
    }

    
    public class IncidentGeneratorService : IIncidentGeneratorService
    {
        private readonly Random _random = new Random();

        // Sample data to pick from
        private readonly List<string> _problemTypes = new List<string>
        {
            "حريق", "ضغط عالى", "استهلاك عالى", "تلف عداد", "كابل مقطوع"
        };
        private readonly List<string> _cabins = new List<string>
        {
            "cab-1-1", "cab-1-2", "cab-1-3", "cab-1-4"
        };

        public StagingIncidentA GenerateIncident()
        {
            bool isClosed = _random.Next(0, 4) == 0; 

            return new StagingIncidentA
            {
                Incident_ID = _random.Next(10000, 500000),
                Problem_Type_Name = _problemTypes[_random.Next(_problemTypes.Count)],
                Cabin_Name = _cabins[_random.Next(_cabins.Count)],
                Source_Channel_Key = 1,
                ActualCreatetDate = DateTime.Now.AddDays(-_random.Next(1, 30)),
                ActualEndDate = isClosed ? DateTime.Now : null, // Set end date if closed
                IsPlanned = false,
                IsGlobal = false,
                PlannedStartDTS = null,
                PlannedEndDTS = null,
                IsActive = !isClosed
            };
        }
    }
}
