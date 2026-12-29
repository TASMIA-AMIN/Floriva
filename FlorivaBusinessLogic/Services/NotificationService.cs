using AutoMapper;
using FlorivaBusinessLogic.DTO.Notification;
using FlorivaBusinessLogic.Interfaces;
using FlorivaDataAccess.Data;
using FlorivaDataAccess.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace FlorivaBusinessLogic.Services
{
    public class NotificationService : INotificationService
    {
        private readonly FlorivaDbContext _context;
        private readonly IMapper _mapper;

        public NotificationService(FlorivaDbContext context, IMapper mapper)
        {
            _context = context;
            _mapper = mapper;
        }

        public List<NotificationResponseDTO> GetNotifications(int userId)
        {
            var notifications = _context.Notifications.Where(x => x.UserId == userId).ToList();

            return _mapper.Map<List<NotificationResponseDTO>>(notifications);
        }

        public void MarkAsRead(int userId, int notificationId)
        {
            var notification = _context.Notifications.FirstOrDefault(x => x.NotificationId == notificationId && x.UserId == userId);

            if (notification == null)
                throw new Exception("Notification not found!");

            notification.IsRead = true;

            _context.SaveChanges();
        }

        public void CreateNotification(int userId, string title, string message)
        {
            var user = _context.Users.FirstOrDefault(x => x.UserId == userId && x.IsActive);

            if (user == null)
                throw new Exception("Active user not found!");

            var notification = new Notification
            {
                UserId = userId,
                Title = title,
                Message = message
            };

            _context.Notifications.Add(notification);

            _context.SaveChanges();
        }

        public void SendNotificationToAll(string title, string message)
        {
            var users = _context.Users.Where(x => x.IsActive).ToList();

            var notifications = new List<Notification>();

            foreach (var user in users)
            {
                notifications.Add(new Notification
                {
                    UserId = user.UserId,
                    Title = title,
                    Message = message
                });
            }

            _context.Notifications.AddRange(notifications);

            _context.SaveChanges();
        }
    }
}
