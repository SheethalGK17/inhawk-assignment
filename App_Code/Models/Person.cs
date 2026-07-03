using System;

namespace PersonManagementSystem.Models
{
    public class Person
    {
        public int PersonId { get; set; }
        public string Name { get; set; }
        public string Address { get; set; }
        public int StateId { get; set; }
        public int DistrictId { get; set; }
        public int OccupationId { get; set; }
        public bool HasLicense { get; set; }
        public string LicenseNumber { get; set; }
        public DateTime DateOfBirth { get; set; }
        public string Gender { get; set; }
        public string MaritalStatus { get; set; }
        public string SpouseName { get; set; }
        public string ProfilePhoto { get; set; }
        public bool IsActive { get; set; }
        public bool TermsAccepted { get; set; }
    }
}
