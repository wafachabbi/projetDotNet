using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AM.ApplicationCore.Domain
{
    public class Flight
    {
        public int FlightId { get; set; }
        public string? AirlineLogo { get; set; }
        public DateTime FlightDate { get; set; }
        public string? Destination { get; set; }
        public string? Departure { get; set; }
        public DateTime EffectiveArrival { get; set; }
        public double EstimatedDuration { get; set; }
        [ForeignKey("MyPlane")]
        public int PlaneId { get; set; }
        //[ForeignKey("PlaneId")]
        public virtual Plane MyPlane { get; set; } // pour la relation many to one * 
        // nom de cle etrangere  
        //public ICollection<Passenger> Passengers { get; set; }
        public virtual ICollection<Ticket>  Tickets { get; set; } 
        // on ajout virtual car il est une proprite de navigation
        public override string ToString()
        {
            return "Destination = " + this.Destination
                + "FlightDate = " + this.FlightDate
                + "EsrimatedDuration = " + this.EstimatedDuration;

        }
    }
}
