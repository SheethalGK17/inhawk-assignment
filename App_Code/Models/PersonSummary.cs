using System;

namespace PersonManagementSystem.Models
{
    public class PersonSummary
    {
        public int PersonId { get; set; }
        public string Name { get; set; }
        public int Age { get; set; }
        public DateTime DateOfBirth { get; set; }
        public string StateName { get; set; }
        public string DistrictName { get; set; }
        public string OccupationName { get; set; }
        public string Languages { get; set; }
        public string Gender { get; set; }
        public string MaritalStatus { get; set; }
        public bool HasLicense { get; set; }
        public string LicenseNumber { get; set; }
        public string ProfilePhoto { get; set; }
        public bool IsActive { get; set; }
    }
}
