using AssigmentENF.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EnfCoreAssigment.Models
{
    internal class AircraftRoute
    {

        public int Num_Of_Passengers { get; set; }

        public decimal price { get; set; }

        public string Arrival { get; set; }

        public string Departure { get; set; }

        public int Duration { get; set; }

        [Required]
        public int AircraftId { get; set; }
        [ForeignKey(nameof(AircraftId))]
        public AirCraft AircraftSSS { get; set; }

 
        [Required]
        public int RouteId { get; set; }
        [ForeignKey(nameof(RouteId))]
        public Route RouteS { get; set; }
    }
}
