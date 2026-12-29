namespace FlorivaMVC.Models
{
   
    public class UserModel
    {
        public int UserId { get; set; }
        public string FullName { get; set; }
        public string Email { get; set; }
        public List<string> RoleNames { get; set; } = new List<string>();
    }
}