using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AssigmentENF.Models
{
    internal class AirLine
    {

        public int AirLineId { get; set; }

        public string? AirLineName { get; set; }

        public string? ContactAddress { get; set; }
   
        public string Cont_Person { get; set; }

        public ICollection<AirCraft> AirCrafts { get; set; }=new List<AirCraft>();

        public ICollection<Employee> Employees { get; set; }=new List<Employee>();

        public ICollection<Transaction01> Transactionss { get; set; }=new List<Transaction01>();
    }
}
