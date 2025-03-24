using System.Collections.Generic;
using System.Globalization;
using System.IO;
using ExamBooking.BusinessLogic;

namespace ExamBooking.Data
{
    /// Author: Sungeun Kim
    /// 3/21/2025
    // <summary>
    /// Implements ICSVImporter and handles reading and writing notification data to and from a csv file
    /// </summary>
    public class NotificationCSVImporter : ICSVImporter<Notification>
    {
        private readonly string filePath;

        // Constructor
        public NotificationCSVImporter(string csvPath)
        {
            filePath = csvPath;
        }

        // Reads all resources from the csv file
        // <returns> A list of notifications </returns>
        public List<Notification> ReadFromCSV()
        {
            var notifications = new List<Notification>();

            if (!File.Exists(filePath))
            {
                return notifications;
            }

            string[] lines = File.ReadAllLines(filePath);

            // Read all the lines one by one in the csv file
            // Skip the first line (header)
            for (int i = 1; i < lines.Length; i++)
            {
                var fields = lines[i].Split(',');
                if (fields.Length < 7)
                {
                    continue;
                }

                string notificationId = fields[0];
                string userId = fields[1];
                string examId = fields[2];
                string type = fields[3];
                string message = fields[4];
                DateTime timestamp = DateTime.Parse(fields[5]);
                string status = fields[6];

                notifications.Add(new Notification(notificationId, userId, examId, type, message, timestamp, status));
            }

            return notifications;
        }

        // Writes a list of notification back to the csv file
        // <param> notifications: List of notifications to write </param>
        public void WriteToCSV(List<Notification> notifications)
        {
            var lines = new List<string>
            {
                "nid,uid,eid,type,message,timestamp,status"
            };

            foreach (var n in notifications)
            {
                lines.Add($"{n.NotificationID},{n.UserID},{n.ExamId},{n.Type},{n.Message},{n.Timestamp},{n.Status}");
            }

            File.WriteAllLines(filePath, lines);
        }
    }
}
