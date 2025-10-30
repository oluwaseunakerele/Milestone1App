using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace ApptScheds.Models
{
    public class AppointmentModel
    {
        [Required]
        [StringLength(20, MinimumLength = 4)]
        [DisplayName("Patient's full name")]
        public string PatientName { get; set; }
        [Required]
        [DataType(DataType.Date)]
        [DisplayName("Appointment request date")]
        public DateTime DateTime { get; set; }
        [Required]
        [DataType(DataType.Currency)]
        [Range(90001, double.MaxValue, ErrorMessage = "Doctors refuse to see pationets unless their net worth is more than $90,000.")]
        [DisplayName("Patient's approximate net worth")]
        public decimal PatientNetWorth { get; set; }
        [Required]
        [DisplayName("Primary Doctor's last name")]
        public string DrName { get; set; }
        [Required]
        [Range(6, 10, ErrorMessage = "Doctors refuse to see pationets unless their pain level is above a 5.")]
        [DisplayName("Patient's perceived level of pain (1 low to 10 high")]
        public int PainLevel { get; set; }
        [Required]
        [DisplayName("Street Address")]
        public string Street { get; set; }
        [Required]
        [DisplayName("City")]
        public string City { get; set; }
        [Required]
        [DisplayName("ZIP code")]
        public int ZIP { get; set; }
        [Required]
        [DisplayName("Email")]
        public string Email { get; set; }
        [Required]
        [DisplayName("Phone Number")]
        public string PhoneNumber { get; set; }

        // contructor
        public AppointmentModel(string patientName, DateTime dateTime, decimal patientNetWorth, string drName, int painLevel)
        {
            PatientName = patientName;
            DateTime = dateTime;
            PatientNetWorth = patientNetWorth;
            DrName = drName;
            PainLevel = painLevel;
        }

        // empty constructor
        public AppointmentModel() {}
    }
}
