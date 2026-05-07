namespace ST10201316_PROG6212_Part2.Models
{
    public class TblManager
    {
        public int ManagerId { get; set; }
        public string ManagerName { get; set; } = null!;
        public string ManagerEmail { get; set; } = null!;
        public string ContactInformation { get; set; } = null!;
        public string Username { get; set; } = null!;
        public virtual TblUser UsernameNavigation { get; set; } = null!;
    }
}
