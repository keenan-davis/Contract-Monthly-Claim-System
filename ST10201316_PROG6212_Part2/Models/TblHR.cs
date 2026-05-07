namespace ST10201316_PROG6212_Part2.Models
{
    public class TblHR
    {
        public int HrId { get; set; }
        public string HrName { get; set; } = null!;
        public string HrEmail { get; set; } = null!;
        public string ContactInformation { get; set; } = null!;
        public string Username { get; set; } = null!;
        public virtual TblUser UsernameNavigation { get; set; } = null!;
    }
}
