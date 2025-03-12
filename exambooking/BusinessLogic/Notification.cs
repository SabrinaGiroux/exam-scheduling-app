using System;

namespace ExamBooking.BusinessLogic
{
    /// <summary>
    /// Manages notifications for upcoming exams and scheduling conflicts
    /// Sends reminders for exams and warns users about overlapping exams
    /// </summary>
    public class Notification
    {
        // Unique ID for the notification
        public string NotificationID { get; set; }
        public string Recipient { get; set; }

        //Notification message 
        public string Message { get; set; }

        // Time when the notification should be sent
        public DateTime ScheduledTime { get; set; }

        //Indicates if the notification has been sent
        public bool IsSent { get; private set; }

        //Constructor initializes a new notification
        public Notification(string notificationID, string recipient, string message, DateTime scheduledTime)
        {
            NotificationID = notificationID;
            Recipient = recipient;
            Message = message;
            ScheduledTime = scheduledTime;
            IsSent = false;
        }

        /// <summary>
        ///Sends the notification to the recipient
        /// </summary>
        public void SendNotification()
        {
            // !!TODO: Implement logic to send notification!!
            IsSent = true;
        }

        /// <summary>
        /// Reschedules a notification to a new time ----------May not need this
        /// </summary>
        public void RescheduleNotification(DateTime newTime)
        {
            // !!TODO: Implement logic to reschedule a notification!!
            ScheduledTime = newTime;
            IsSent = false;
        }

        // Cancels a scheduled notification
        public void CancelNotification()
        {
            //!!TODO:Implement logic to cancel a notification!!
            IsSent = false;
        }

        //Generates an alert message if an exam conflict is detected
        public static Notification CreateConflictAlert(string recipient, string exam1, string exam2, DateTime conflictTime)
        {
            //!!TODO:Implement logic !!
        }
    }
}
