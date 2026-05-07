using System.ComponentModel.DataAnnotations;

namespace ST10201316_PROG6212_Part2.Models
{
    public class Claims
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "Hours worked is required.")]
        [Range(0, int.MaxValue, ErrorMessage = "Hours worked must be a positive number.")]
        public int HoursWorked { get; set; }

        [Required(ErrorMessage = "Hourly rate is required.")]
        [Range(0.01, double.MaxValue, ErrorMessage = "Hourly rate must be greater than zero.")]
        public decimal HourlyRate { get; set; }

        public string AdditionalNotes { get; set; }

        public string Status { get; set; } = "Pending";

        public DateTime SubmissionDate { get; set; } = DateTime.Now;

        public string UploadedFileName { get; set; }
    }
}
