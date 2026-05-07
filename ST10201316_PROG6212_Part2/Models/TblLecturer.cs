namespace ST10201316_PROG6212_Part2.Models
{
    public class TblLecturer
    {
        public int LecturerId { get; set; }

        public string LecturerName { get; set; } = null!;
        public string LecturerEmail { get; set; } = null!;
        public int HoursWorked { get; set; }


        public decimal HourlyRate { get; set; }

        public string AdditionalNotes { get; set; } = null!;
        public string Username { get; set; } = null!;

        public virtual TblUser UsernameNavigation { get; set; } = null!;
    }
}
