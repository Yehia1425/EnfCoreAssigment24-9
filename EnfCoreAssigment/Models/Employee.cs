using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AssigmentENF.Models
{
    internal class Employee
    {

        public int Id { get; set; }

        public string? Name { get; set; }
    
        public string? Address { get; set; }

        public char Gender { get; set; }
      
        public string? Position { get; set; }
      
        public DateTime BD_Year { get; set; }
    

        public DateTime BD_Month { get; set; }


        public DateTime BD_Day { get; set; }
  

        public int Al_Id { get; set; }

        public AirLine? AirLineWork { get; set; }


    }
}
