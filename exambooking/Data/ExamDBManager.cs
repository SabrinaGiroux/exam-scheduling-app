namespace ExamBooking.DataAccess
{
    /// Author: Sungeun Kim 
    // <summary>
    /// Manages database operations related to exams
    /// </summary>
    public class ExamDatabaseManager
    {
        /// <summary>
        /// Retrieves all exams from the database
        /// </summary>
        public List<Exam> GetAllExams()
        {
            // !!TODO: Implement database query to fetch all exams!!
            return null;
        }

        /// <summary>
        /// Retrieves exams by course code
        /// </summary>
        public List<Exam> GetExamsByCourse(string courseCode)
        {
            //!!ODO: Implement database query to fetch exams by course!!
            return null;
        }

        /// <summary>
        /// Adds a new exam to the database
        /// </summary>
        public bool AddExam(Exam exam)
        {
            // !!TODO: Implement database insertion logic!!
            return false;
        }

        // silmilar logic for deleting, modifying
    }
}
