using EnfCoreAssigment.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AssigmentENF.Models
{
    internal class Route
    {
 
        public int Id { get; set; }

        public string? Distance { get; set; }
    
        public string? Destination { get; set; }

        public string? Origin { get; set; }

        public string? Classification { get; set; }


        public ICollection<AircraftRoute> AircraftRoutes { get; set; } = new List<AircraftRoute>();
    }
}
