using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AM.ApplicationCore.Domain
{
    public enum PlaneType { Boing, Airbus}
    public class Plane
    {
        public int PlaneId { get; set; }
        // l'attribut est reelement privé
        //le cle primaire par defaut dans la base il faut qu'il a ID dans le nom 
        [Range(0,int.MaxValue)]
        public int Capacity { get; set; }
        public DateTime ManufactureDate { get; set; } 
        public PlaneType PlaneType { get; set; }
        public virtual ICollection<Flight> Flights { get; set; }   // pour la relation one to many 1
        public override string ToString()
        {
            return "PlaneId = " + this.PlaneId
                + "Capacity = " + this.Capacity
                 + "ManufactureDate = " + this.ManufactureDate;
        }

      
        //public Plane(PlaneType pt, int capacity, DateTime date)
        //{
        //    this.PlaneType = pt;
        //    this.Capacity = capacity;
        //    this.ManufactureDate = date;
            
        //}
        //public Plane() 
        //{ 

        //}



    }
}
