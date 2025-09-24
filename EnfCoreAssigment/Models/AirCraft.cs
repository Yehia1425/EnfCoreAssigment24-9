using EnfCoreAssigment.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AssigmentENF.Models
{
    internal class AirCraft
    {

        public int Id { get; set; }
      
        public int Capacity { get; set; }

        public string Model { get; set; }
      
        public int MajPilot { get; set; }

        public string? Assistant { get; set; }
        
        public int Host01 { get; set; }
       
        public int Host02 { get; set; }
   
        public int AirlineId { get; set; }

        public AirLine AirLineManger { get; set; }



        public Crew Crews { get; set; }

        public ICollection<AircraftRoute> AircraftRoutes { get; set; } = new List<AircraftRoute>();
    }
}
