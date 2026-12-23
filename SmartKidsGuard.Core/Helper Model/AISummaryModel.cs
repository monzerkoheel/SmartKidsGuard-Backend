using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartKidsGuard.Core.Helper_Model
{
    public class AISummaryModel
    {
        public int ChildId { get; set; }
        public LocationPoint StartLocation { get; set; }
        public LocationPoint EndLocation { get; set; }
        public double? DistanceFromHome { get; set; }
        public double? DistanceFromSchool { get; set; }
        public string? NewEvent {  get; set; } 
        public class LocationPoint
        {
            public decimal Latitude { get; set; }
            public decimal Longitude { get; set; }
            public DateTime Timestamp { get; set; }
        }
    }
}
