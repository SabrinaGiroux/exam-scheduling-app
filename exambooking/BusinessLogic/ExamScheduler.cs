namespace ExamBooking.BusinessLogic
{
    /// Author: Sungeun Kim 
    // <summary>
    /// This class manages the scheduling of exams and prevents conflicts
    /// </summary>
    public class ExamScheduler
    {
        // List of scheduled exams
        private List<Exam> scheduledExams;

        /// <summary>
        /// Constructor to initialize the exam scheduler
        /// </summary>
        public ExamScheduler()
        {
            // !!TODO: Initialize exam scheduler properties!!
        }

        /// <summary>
        /// Schedules a new exam, checking for conflicts
        /// </summary>
        public bool ScheduleExam(Exam newExam)
        {
            // !!TODO: Implement scheduling logic with conflict detection!!
            return false;
        }

        /// <summary>
        /// Checks if an exam conflicts with another scheduled exam
        /// </summary>
        private bool CheckExamConflict(Exam exam1, Exam exam2)
        {
            // !!TODO: Implement exam conflict detection logic!!
            return false;
        }

        // Updates an existing exam
        public void UpdateExam(string examID, Exam updatedExam)
        {
            // !!TODO:Implement logic to update an existing exam!
        }

        //Deletes an exam
        public void DeleteExam(string examID)
        {
            //!!TODO: Implement logic to delete an exam!!
        }
    }
}
