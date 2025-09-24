using AssigmentENF.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EnfCoreAssigment.Models
{
    internal class Crew
    {
        [Key] 
        public int CrewId { get; set; }
        public string MajPoilt  { get; set; }
        public string AssistPoilt { get; set; }

        public int Host01 { get; set; }
        public int Host02 { get; set; }

        public int AirCraftId { get; set; }
        public AirCraft AirCrafts { get; set; }
    }
}
