using System;

namespace ExamBooking.BusinessLogic
{
    ///Author: Sungeun Kim
    ///3/21/2025
    // <summary>
    /// Manages notifications for upcoming exams and scheduling conflicts
    /// Sends reminders for exams and warns users about overlapping exams
    /// </summary>
    public class Notification
    {
        // id for the notification
        public string NotificationID { get; set; }

        //user receiving the notification
        public string UserID { get; set; }

        // Related exam id
        public string ExamId { get; set; }

        // Notification type: Reminder, Conflict, Update
        public string Type { get; set; }

        //Notification message 
        public string Message { get; set; }

        // Date & time of creation
        public DateTime Timestamp { get; set; }

        //Indicates if the notification has been sent or pending
        public string Status { get; set; }

        //Constructor initializes a new notification
        public Notification(string notificationId, string userId, string examId, string type, string message, DateTime timestamp, string status)
        {
            NotificationId = notificationId;
            UserId = userId;
            ExamId = examId;
            Type = type;
            Message = message;
            Timestamp = timestamp;
            Status = status;
        }
    }
}
