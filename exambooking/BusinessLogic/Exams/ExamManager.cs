using ExamBooking.BusinessLogic.Users;
using ExamBooking.Data;
namespace ExamBooking.BusinessLogic
{
    public class ExamManager
    {
        //public static ExamCSVImporter examImporter = new ExamCSVImporter("./Data/exams.csv");
        //public static UserCSVImporter userImporter = new UserCSVImporter("./Data/user.csv");

        private readonly ExamBookingContext _context;

        private List<Exam> exams = new List<Exam>();
        public ExamManager()
        {

        }

        public void CreateExam(Exam newExam)
        {
            exams.Add(newExam);
            examImporter.WriteToCSV(exams);
        }

        public void EditExam(int examId, Exam updatedExam)
        {
            List<Exam> examsFromAFile = examImporter.ReadFromCSV();

            // Find the exam by its ID
            Exam? examToEdit = examsFromAFile.FirstOrDefault(exam => exam.ExamID == examId);

            if (examToEdit != null)
            {
                // Update the found exam with the new details
                int index = examsFromAFile.IndexOf(examToEdit);
                examsFromAFile[index] = updatedExam;

                // Write the updated list back to the CSV
                examImporter.WriteToCSV(examsFromAFile);
            }
        }

        public Exam ViewExam(int examId)
        {
            List<Exam> examsFromAFile = examImporter.ReadFromCSV();

            // Find the exam by its ID (examId)
            Exam? examToView = examsFromAFile.FirstOrDefault(exam => exam.ExamID == examId);

            // If the exam is found, return it; otherwise, return null
            if (examToView != null)
            {
                return examToView;
            }

            return null;  // No exam found with the given ID
        }

        public string ViewAllExams()
        {
            List<Exam> examsFromAFile = examImporter.ReadFromCSV();
            string builder = "";
            foreach (var exam in examsFromAFile)
            {
                builder += exam + "\n";
            }
            return builder;
        }

        public List<Exam> GetUserExams(User user, DateTime start, DateTime end)
        {
            List<Exam> userExams = new List<Exam>();
            List<Exam> examsFromAFile = examImporter.ReadFromCSV();  // Read all exams

            // Loop through each exam
            foreach (Exam exam in examsFromAFile)
            {
                Console.WriteLine($"Exam: {exam.Attendees.Contains(user)}, Start: {exam.StartTime}, End: {exam.EndTime}");
                // Check if the user is in the list of attendees for this exam
                if (exam.Attendees.Contains(user))
                {
                    // Check if the exam is within the specified date range
                    if (exam.StartTime.Date >= start.Date && exam.EndTime.Date <= end.Date)
                    {
                        Console.WriteLine($"Exam {exam.EventTitle} is within date range.");
                        userExams.Add(exam);
                    }
                    else
                    {
                        Console.WriteLine($"Exam {exam.EventTitle} is NOT within date range.");
                    }

                }

            }
            return userExams;
        }

        //     public List<Exam> GetEventResource(Resource resource, DateTime start, DateTime end){
        //         List<Exam> userExams = new List<Exam>();
        //         List<Exam> examsFromAFile = examImporter.ReadFromCSV();  // Read all exams

        // // Loop through each exam
        //         foreach (Exam exam in examsFromAFile){
        //     // Check if the user is in the list of attendees for this exam
        //             if (exam.Resources.Contains(resource)){
        //         // Check if the exam is within the specified date range
        //                 if (exam.StartTime >= start && exam.EndTime <= end){
        //             // Add the exam to the list if it matches both conditions
        //                     userExams.Add(exam);
        //                 }
        //             }

        //         }
        //         return userExams;
        //     }

        public void AttendExam(int index, User user)
        {
            if (index >= 0 && index < exams.Count)
            {
                if (!exams[index].Attendees.Contains(user))
                {
                    exams[index].Attendees.Add(user);
                    examImporter.WriteToCSV(exams);
                }
            }
        }

        public void RemoveAttendee(int index, User user)
        {
            if (index >= 0 && index < exams.Count)
            {
                if (exams[index].Attendees.Contains(user))
                {
                    exams[index].Attendees.Remove(user);
                    examImporter.WriteToCSV(exams);
                }
            }
        }

        public List<User> ViewAttendees(int index)
        {
            if (index >= 0 && index < exams.Count)
            {
                return new List<User>(exams[index].Attendees);
            }
            return null;
        }






    }
}
// namespace ExamBooking.BusinessLogic{
//     /// Author: Sungeun Kim
//     //  <summary>
//     /// This will Handle exam creation, editing, deletion
//     /// </summary>
//     public class ExamManager{
//         private List<Exam> exams;
//         public ExamManager(){
//             exams = new List<Exam>();
//         }

//         public int Length(){
//             return exams.Count();
//         }

//         public List<Exam> GetExams(){
//             return exams;
//         }
//         //view an event
//         public Exam ViewExam(int id){
//             Exam matchedExam = null;
//             foreach(Exam exam in exams){
//                 if (exam.ExamID == id){
//                     matchedExam = exam;
//                     break;
//                 }
//             }
//             if (matchedExam != null){
//                 return matchedExam;
//             }
//             return matchedExam;
//         }

//         public void AddExam(Exam exam){
//             exams.Add(exam);
//         }

//         public void UpdateExam(int examId, Exam updatedExam){
//             Exam matchedExam = null;
//             foreach(Exam exam in exams){
//                 if (exam.ExamID == examId){
//                     matchedExam = exam;
//                     break;
//                 }
//             }
//             if (matchedExam != null){
//                 matchedExam.CourseCode = updatedExam.CourseCode;
//                 matchedExam.Section = updatedExam.Section;
//                 matchedExam.CourseName = updatedExam.CourseName;
//                 matchedExam.Instructor = updatedExam.Instructor;
//                 matchedExam.NumberOfStudents = updatedExam.NumberOfStudents;
//                 matchedExam.Location = updatedExam.Location;
//                 matchedExam.Date = updatedExam.Date;
//                 matchedExam.StartTime = updatedExam.StartTime;
//                 matchedExam.EndTime = updatedExam.EndTime;
//             }
//         }

//         public void DeleteExam(int examId){
//             Exam matchedExam = null;
//             foreach(Exam exam in exams){
//                 if (exam.ExamID == examId){
//                     matchedExam = exam;
//                     break;
//                 }
//             }
//             if(matchedExam != null){
//                 exams.Remove(matchedExam);
//             }
//         }

//         private bool CheckExamConflict(Exam exam1, Exam exam2)
//         {
//             if(exam1.ExamID != exam2.ExamID){
//                 return true;
//             }
//             return false;
//         }



//         public override string ToString(){
//             String builder = "";
//             if (exams.Count() > 0){
//                 foreach(Exam exam in exams)
//                     builder += exam + "\n";
//             }
//             return builder;
//         }

//         // public List<Exam> ViewAllExams(User user, DateTime startDate, DateTime endDate){
//         //     if (user.Role == "Student"){

//         //     }
//         // }
//     }

//         // /// <summary>
//         // /// Creates a new exam and adds it to program
//         // /// </summary>
//         // public void CreateExam(Exam exam)
//         // {
//         //     //!TODO: Implement exam creation logic!!
//         // }

//         // /// <summary>
//         // /// Modify an existing exam in the program
//         // /// </summary>
//         // public void EditExam(string examID, Exam updatedExam)
//         // {
//         //     // !!TODO: Implement exam modifying logic!!
//         // }

//         // /// <summary>
//         // /// Deletes an existing exam from the profram
//         // /// </summary>
//         // public void DeleteExam(string examID)
//         // {
//         //     //!!TODO: Implement exam deletion logic!!
//         // }
// }
