namespace ST10201316_PROG6212_Part2.Models
{
    public class TblUser
    {
        public string Username { get; set; } = null!;
        public string Password { get; set; } = null!;
        public virtual ICollection<TblLecturer> TblLecturer { get; set; } = new List<TblLecturer>();
        public virtual ICollection<TblManager> TblManager { get; set; } = new List<TblManager>();
        public virtual ICollection<TblCoordinator> TblCoordinator { get; set; } = new List<TblCoordinator>();
        public virtual ICollection<TblHR> TblHR { get; set; } = new List<TblHR>();
    }
}
