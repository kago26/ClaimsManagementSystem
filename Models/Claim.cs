using System;
using System.ComponentModel.DataAnnotations;

namespace ClaimsManagementSystem.Models
{
    public class ClaimRequest
    {
        public int Id { get; set; }

        [Required]
        public string LecturerId { get; set; } = string.Empty;

        [Required]
        [Display(Name = "Lecturer Name")]
        public string LecturerName { get; set; } = string.Empty;

        [Required]
        [Range(0.1, double.MaxValue, ErrorMessage = "Hours must be greater than 0")]
        [Display(Name = "Hours Worked")]
        public decimal HoursWorked { get; set; }

        [Required]
        [Range(0.1, double.MaxValue, ErrorMessage = "Rate must be greater than 0")]
        [Display(Name = "Hourly Rate")]
        public decimal HourlyRate { get; set; }

        [Display(Name = "Total Amount")]
        public decimal TotalAmount => HoursWorked * HourlyRate;

        [Display(Name = "Additional Notes")]
        [StringLength(500)]
        public string? AdditionalNotes { get; set; }

        [Display(Name = "Supporting Document")]
        public string? DocumentPath { get; set; }

        [Display(Name = "Original File Name")]
        public string? OriginalFileName { get; set; }

        public ClaimStatus Status { get; set; } = ClaimStatus.Pending;

        [Display(Name = "Submitted Date")]
        public DateTime SubmittedDate { get; set; } = DateTime.Now;

        [Display(Name = "Processed Date")]
        public DateTime? ProcessedDate { get; set; }

        public string? ProcessedBy { get; set; }

        [Display(Name = "Rejection Reason")]
        public string? RejectionReason { get; set; }
    }

    public enum ClaimStatus
    {
        Pending,
        Approved,
        Rejected
    }
}