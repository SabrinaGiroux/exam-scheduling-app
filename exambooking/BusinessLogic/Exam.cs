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

        // List of students registered for the exam
        public List<string> RegisteredStudents { get; set; }

        /// <summary>
        /// Constructor to initialize an exam event
        /// </summary>
        public Exam()
        {
            // !!TODO: Initialize exam properties!!
        }

        /// <summary>
        /// Registers a student for the exam
        /// </summary>
        public void RegisterStudent(string studentID)
        {
            // !!TODO: Implement student registration logic!!
        }

        /// <summary>
        /// Removes a student from the exam
        /// </summary>
        public void RemoveStudent(string studentID)
        {
            // !!TODO: Implement student remove logic!!
        }
    }
}
