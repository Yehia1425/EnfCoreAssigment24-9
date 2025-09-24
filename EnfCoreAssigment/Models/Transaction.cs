using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AssigmentENF.Models
{
    internal class Transaction01
    {
    
        public int Id { get; set; }
     
        public string?  Description { get; set; }

        public decimal Amount { get; set; }

        public DateTime Date { get; set; }


        public int Al_Id { get; set; }

        public AirLine AirlineRecord { get; set; }


    }
}
