using FlorivaBusinessLogic.DTO.Notification;
using System;
using System.Collections.Generic;
using System.Text;

namespace FlorivaBusinessLogic.Interfaces
{
    public interface INotificationService
    {
        List<NotificationResponseDTO> GetNotifications(int userId);
        void MarkAsRead(int userId, int notificationId);

        void CreateNotification(int userId, string title, string message);
        void SendNotificationToAll(string title, string message);
    }
}
