using System;
using System.ComponentModel.DataAnnotations;

namespace SmartDentWeb.Entity
{
    public class Patient
    {
        public int PatientID { get; set; }

        [Required]
        [StringLength(11)]
        public string? TCNo { get; set; }

        [Required]
        public string? FullName { get; set; }

        [Required]
        public DateOnly BirthDate { get; set; }

        [Required]
        public string? Phone { get; set; }

        [Required]
        [EmailAddress]
        public string? Email { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}