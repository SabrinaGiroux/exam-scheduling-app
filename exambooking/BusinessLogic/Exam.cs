namespace ExamBooking.BusinessLogic
{
    /// Author: Sungeun Kim
    //  <summary>
    /// Represents an exam event.
    /// This stores course details, scheduling time, and location
    /// </summary>
    public class Exam
    {
        // Unique identifier for the exam
        public string ExamID { get; set; }

        // Course associated with the exam
        public string CourseCode { get; set; }

        // Instructor name
        public string Instructor { get; set; }

        // Exam start time
        public DateTime StartTime { get; set; }

        // Exam end time
        public DateTime EndTime { get; set; }

        // Exam location
        public string Location { get; set; }

        /// <summary>
        /// Constructor to initialize an exam event
        /// </summary>
        public Exam()
        {
            // TODO: Initialize exam properties
        }
    }
}
