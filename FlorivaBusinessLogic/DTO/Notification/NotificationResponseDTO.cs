using System;
using System.Collections.Generic;
using System.Text;

namespace FlorivaBusinessLogic.DTO.Notification
{
    public class NotificationResponseDTO
    {
        public int NotificationId { get; set; }

        public int UserId { get; set; }

        public string Title { get; set; }

        public string Message { get; set; }

        public DateTime CreatedAt { get; set; }

        public bool IsRead { get; set; }
    }
}
