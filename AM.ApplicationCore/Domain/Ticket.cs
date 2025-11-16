using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AM.ApplicationCore.Domain
{
    [PrimaryKey("FlightFK","PassengerFK")]
    public class Ticket
    {
        public double Prix { get; set; }
        public int Siege { get; set; }
        public bool VIP { get; set; }
        [ForeignKey("MyFlight")]
        public int FlightFK { get; set; }
        
        [ForeignKey("MyPassenger")]
        public string PassengerFK { get; set; }
        // or [ForeignKey("PassengerFK")]
        //pour la relation * to 1
        public virtual Flight MyFlight { get; set; }
        public virtual Passenger MyPassenger { get; set; }
    }
}
