namespace ExamBooking.BusinessLogic{
    /// Author: Sungeun Kim
    //  <summary>
    /// This will Handle exam creation, editing, deletion
    /// </summary>
    public class ExamManager{
        private List<Exam> exams;
        public ExamManager(){
            exams = new List<Exam>();
        }

        public int Length(){
            return exams.Count();
        }

        public List<Exam> GetExams(){
            return exams;
        }
        //view an event
        public Exam ViewExam(int id){
            Exam matchedExam = null;
            foreach(Exam exam in exams){
                if (exam.ExamID == id){
                    matchedExam = exam;
                    break;
                }
            }
            if (matchedExam != null){
                return matchedExam;
            }
            return matchedExam;
        }

        public void AddExam(Exam exam){
            exams.Add(exam);
        }

        public void UpdateExam(int examId, Exam updatedExam){
            Exam matchedExam = null;
            foreach(Exam exam in exams){
                if (exam.ExamID == examId){
                    matchedExam = exam;
                    break;
                }
            }
            if (matchedExam != null){
                matchedExam.CourseCode = updatedExam.CourseCode;
                matchedExam.Section = updatedExam.Section;
                matchedExam.CourseName = updatedExam.CourseName;
                matchedExam.Instructor = updatedExam.Instructor;
                matchedExam.NumberOfStudents = updatedExam.NumberOfStudents;
                matchedExam.Location = updatedExam.Location;
                matchedExam.Date = updatedExam.Date;
                matchedExam.StartTime = updatedExam.StartTime;
                matchedExam.EndTime = updatedExam.EndTime;
            }
        }

        public void DeleteExam(int examId){
            Exam matchedExam = null;
            foreach(Exam exam in exams){
                if (exam.ExamID == examId){
                    matchedExam = exam;
                    break;
                }
            }
            if(matchedExam != null){
                exams.Remove(matchedExam);
            }
        }

        private bool CheckExamConflict(Exam exam1, Exam exam2)
        {
            if(exam1.ExamID != exam2.ExamID){
                return true;
            }
            return false;
        }



        public override string ToString(){
            String builder = "";
            if (exams.Count() > 0){
                foreach(Exam exam in exams)
                    builder += exam + "\n";
            }
            return builder;
        }

        // public List<Exam> ViewAllExams(User user, DateTime startDate, DateTime endDate){
        //     if (user.Role == "Student"){

        //     }
        // }
    }
        
        // /// <summary>
        // /// Creates a new exam and adds it to program
        // /// </summary>
        // public void CreateExam(Exam exam)
        // {
        //     //!TODO: Implement exam creation logic!!
        // }

        // /// <summary>
        // /// Modify an existing exam in the program
        // /// </summary>
        // public void EditExam(string examID, Exam updatedExam)
        // {
        //     // !!TODO: Implement exam modifying logic!!
        // }

        // /// <summary>
        // /// Deletes an existing exam from the profram
        // /// </summary>
        // public void DeleteExam(string examID)
        // {
        //     //!!TODO: Implement exam deletion logic!!
        // }
}
