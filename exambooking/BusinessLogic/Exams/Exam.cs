using ExamBooking.BusinessLogic.Users;
using ExamBooking.Data;

namespace ExamBooking.BusinessLogic
{
    /// Author: Sungeun Kim
    //  <summary>
    /// Represents an exam event, including scheduling details, assigned teacher, room, and registered students/resources.
    /// </summary>
    public class Exam
    {
        // Unique identifier for the exam
        public int ExamID { get; set; }
        // Title of the exam event
        public string EventTitle { get; set; }

        // Description of the exam like ourse info
        public string EventDescription { get; set; }

        // Associated teacher (navigation property)
        public Teacher Teacher { get; set; }
        // Foreign key to the teacher
        public int TeacherId { get; set; }

        //public int NumberOfStudents { get; set; }

        // Exam location
        //public string Location { get; set; }

        // Date of the exam - UTC
        public DateTime Date { get; set; }

        // Exam start time - UTC
        public DateTime StartTime { get; set; }

        // Exam end time - UTC
        public DateTime EndTime { get; set; }

        public List<Student> Attendees { get; set; } = new();

        // navigation property to track the resources associated with each exam, excludind room
        public List<Resource> ProvidedResources { get; set; } = new();

        // Fk for the exam room
        public int? RoomId { get; set; }

        // Navigation property to room resource
        public Resource? Room { get; set; }

        /// <summary>
        /// Constructor to initialize an exam event
        /// </summary>
        public Exam(int examID, string eventTitle, string eventDescription, DateTime date, DateTime startTime, DateTime endTime, int teacherId, int? roomId = null)
        {
            ExamID = examID;
            EventTitle = eventTitle;
            EventDescription = eventDescription;
            TeacherId = teacherId;
            Date = date.ToUniversalTime();
            StartTime = startTime.ToUniversalTime();
            EndTime = endTime.ToUniversalTime();
            RoomId = roomId;
        }

        // Returns exam details as string
        public override string ToString()
        {
            return $"Exam ID: {ExamID}\n" +
                $"Event Title: {EventTitle}\n" +
                $"Event Description: {EventDescription}\n" +
                $"Date: {Date:yyyy-MM-dd}\n" +
                $"Start Time: {StartTime:HH:mm}\n" +
                $"End Time: {EndTime:HH:mm}\n" +
                $"Room ID: {(RoomId.HasValue ? RoomId.ToString() : "Not Assigned")}";
        }
    }
}
