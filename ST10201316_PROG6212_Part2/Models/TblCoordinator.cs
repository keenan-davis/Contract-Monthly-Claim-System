namespace ST10201316_PROG6212_Part2.Models
{
    public class TblCoordinator
    {
        public int CoordinatorId { get; set; }
        public string CoordinatorName { get; set; } = null!;
        public string CoordinatorEmail { get; set; } = null!;
        public string ContactInformation { get; set; } = null!;
        public string Username { get; set; } = null!;
        public virtual TblUser UsernameNavigation { get; set; } = null!;
    }
}
