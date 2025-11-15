using System.Collections.Generic;

namespace Zain_Elhilaly.DTOs
{
    public class PropertyFilterOptionsDto
    {
        public List<string> Locations { get; set; } = new();
        public List<string> Types { get; set; } = new();
        public List<string> Statuses { get; set; } = new();
        public List<int> BedroomCounts { get; set; } = new();
        public List<int> BathroomCounts { get; set; } = new();
    }
}

