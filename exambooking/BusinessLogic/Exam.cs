namespace ExamBooking.BusinessLogic{
    /// Author: Sungeun Kim
    //  <summary>
    /// Represents an exam event.
    /// This stores course details, scheduling time, and location
    /// </summary>
    public class Exam
    {
        // Unique identifier for the exam
        public int ExamID { get; set; }

        public string EventTitle { get; set; }

        public string EventDescription { get; set; }

        // Course associated with the exam
        public string CourseCode { get; set; }

        public int Section {get; set; }

        public string CourseName { get; set; }

        // Instructor name
        public string Instructor { get; set; }

        public int NumberOfStudents { get; set; }

        // Exam location
        public string Location { get; set; }

        public DateTime Date { get; set; }

        // Exam start time
        public DateTime StartTime { get; set; }

        // Exam end time
        public DateTime EndTime { get; set; }


        // List of students registered for the exam
        //public List<string> RegisteredStudents { get; set; }

        /// <summary>
        /// Constructor to initialize an exam event
        /// </summary>
        public Exam(int examId, string courseCode, int section, string courseName, string instructor, int numberOfStudents, string location, DateTime date, DateTime startTime, DateTime endTime) 
        {
            ExamID = examId;
            CourseCode = courseCode;
            Section = section;
            CourseName = courseName;
            Instructor = instructor;
            NumberOfStudents = numberOfStudents;
            Location = location;
            Date = date;
            StartTime = startTime;
            EndTime = endTime;
        }

        public override string ToString(){
         return $"Exam ID: {ExamID}\n" +
               $"Course Code: {CourseCode}\n" +
               $"Section: {Section}\n" +
               $"Course Name: {CourseName}\n" +
               $"Instructor: {Instructor}\n" +
               $"Number of Students: {NumberOfStudents}\n" +
               $"Location: {Location}\n" +
               $"Date: {Date.ToString("yyyy-MM-dd")}\n" +
               $"Start Time: {StartTime.ToString("HH:mm")}\n" +
               $"End Time: {EndTime.ToString("HH:mm")}";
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

