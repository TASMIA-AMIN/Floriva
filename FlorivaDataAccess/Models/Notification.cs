using System.ComponentModel.DataAnnotations;

namespace FlorivaDataAccess.Models
{
    public class Notification
    {
        [Key]
        public int NotificationId { get; set; }

        public int UserId { get; set; }

        [Required(ErrorMessage = "Please Enter the Title!")]
        [StringLength(100, ErrorMessage = "Length Exceeded!")]
        public string Title { get; set; }

        [Required(ErrorMessage = "Please Enter the Message!")]
        [StringLength(500,ErrorMessage = "Length Exceeded!")]
        public string Message { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.Now;

        public bool IsRead { get; set; } = false;

        public User User { get; set; } = null!;
    }
}
