using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AM.ApplicationCore.Domain
{
    public class Passenger
    {
        // public int PassengerId { get; set; }

        [MinLength(3,ErrorMessage ="Longueur minimale 3")]
        [MaxLength(25, ErrorMessage = "Longueur maximale 25")]
        public string FirstName { get; set; }
        public string LastName { get; set; }
        [RegularExpression(@"^\d{8}$")]
        public string TelNumber { get; set; }
        //annotation key pour cle primaire 
        [Key]
        //annoation pour champ de 7 caractere
        [StringLength(7)]
        public string PassportNumber { get; set; }
        [DataType(DataType.EmailAddress)]
       // [EmailAddress]
        public string EmailAddress { get; set; }
        [Display(Name ="Date of birth")]
        [DataType(DataType.Date)]
        public DateTime BirthDate { get; set; }
        // public ICollection<Flight> Flights { get; set; }
        public virtual ICollection<Ticket> Tickets { get; set; }
        public override string ToString()
        {
            return "FirstName = " + this.FirstName
                + " LastName = " + this.LastName
                + " EmailAddress = " + this.EmailAddress;
        }
    }
}
