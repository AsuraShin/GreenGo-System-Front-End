using System;
using System.ComponentModel.DataAnnotations;

namespace GreenGo.Models
{
    public class PersonalInformationViewModel
    {
        // These names must match the JSON properties from your Backend API
        public string FullName { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
        public string Title { get; set; }

        [DataType(DataType.Date)]
        public DateTime? DateOfBirth { get; set; }

        public string Country { get; set; }
    }
}