using ExamBooking.BusinessLogic.Users;
using ExamBooking.Data;

namespace ExamBooking.BusinessLogic
{
    /// Author: Sungeun Kim
    //  <summary>
    /// Represents an exam event.
    /// This stores course details, scheduling time, and location
    /// </summary>
    public class Exam
    {
        //public static UserCSVImporter userImporter = new UserCSVImporter("./Data/user.csv");
        // Unique identifier for the exam
        public int ExamID { get; set; }

        public string EventTitle { get; set; }

        public string EventDescription { get; set; }

        // Course associated with the exam
        //public string CourseCode { get; set; }

        //public int Section {get; set; }

        //public string CourseName { get; set; }

        //Teacher for the exam
        public Teacher Teacher { get; set; }

        public int TeacherId { get; set; }

        //public int NumberOfStudents { get; set; }

        // Exam location
        //public string Location { get; set; }

        public DateTime Date { get; set; }

        // Exam start time
        public DateTime StartTime { get; set; }

        // Exam end time
        public DateTime EndTime { get; set; }

        public List<Student> Attendees { get; set; } = new();

        // navigation property to track the resources associated with each exam
        public List<Resource> ProvidedResources { get; set; } = new();


        // !! COMMENTED OUT !!: userImporter.ReadFromCSV();
        //public List<Resource> Resources { get; set; } = new List<User>();

        // public List<User> Attendees { get; set; }
        //These properties will be used for the extra feature of events:
        //public List<Teacher/Admin> RequiredStaff { get; set; }
        // public List<Resource> RequiredResources { get; set; }


        // List of students registered for the exam
        //public List<string> RegisteredStudents { get; set; }

        /// <summary>
        /// Constructor to initialize an exam event
        /// </summary>
        public Exam(int examID, string eventTitle, string eventDescription, DateTime date, DateTime startTime, DateTime endTime, int teacherId)
        {
            ExamID = examID;
            // CourseCode = courseCode;
            EventTitle = eventTitle;
            EventDescription = eventDescription;
            // Section = section;
            // CourseName = courseName;
            // NumberOfStudents = numberOfStudents;
            // Location = location;
            TeacherId = teacherId;
            Date = date.ToUniversalTime();
            StartTime = startTime.ToUniversalTime();
            EndTime = endTime.ToUniversalTime();
            // Attendees = new List<User>();
            // RequiredResources = new List<Resource>();
        }

        // public override string ToString(){
        //     return
        //          //$"Exam ID: {ExamID}\n" +
        // //        $"Course Code: {CourseCode}\n" +
        // //        $"Section: {Section}\n" +
        // //        $"Course Name: {CourseName}\n" +
        // //        $"Instructor: {Instructor}\n" +
        // //        $"Number of Students: {NumberOfStudents}\n" +
        // //        $"Location: {Location}\n" +
        public override string ToString()
        {
            return $"Exam ID: {ExamID}\n" +
                $"Event Title: {EventTitle}\n" +
                $"Event Description: {EventDescription}\n" +
                $"Date: {Date.ToString("yyyy-MM-dd")}\n" +
                $"Start Time: {StartTime.ToString("HH:mm")}\n" +
                $"End Time: {EndTime.ToString("HH:mm")}\n";
        }
        // public override string ToString(){
        //       string attendeesList = Attendees.Count > 0 ? string.Join(", ", Attendees) : "No attendees";
        //     return $"Exam ID: {ExamID}\n" +
        //         $"Event Title: {EventTitle}\n" +
        //         $"Event Description: {EventDescription}\n" +
        //         $"Date: {Date.ToString("yyyy-MM-dd")}\n" +
        //         $"Start Time: {StartTime.ToString("HH:mm")}\n" +
        //         $"End Time: {EndTime.ToString("HH:mm")}\n Attendees: {attendeesList}";
        // }



        // public void AddAttendee(User user){
        //     // if(!Attendees.Contains(user)){
        //     //     Attendees.Add(user);
        //     // }
        // }

        // public void RemoveAttendee(User user){
        //     // if(!Attendees.Contains(user)){
        //     //     Attendees.Remove(user);
        //     // }
        // }

        // public void AddResource(Resource resource){
        //     // if (!RequiredResources.Contains(resource)){
        //     //     RequiredResources.Add(resource);
        //     //     resource.Reserve(this);
        //     // }
        // }

        // public void RemoveResource(Resource resource){
        //     // if (!RequiredResources.Contains(resource)){
        //     //     RequiredResources.Remove(resource);
        //     //     resource.Release(this);
        //     // }
        // }

        public void UpdateTime(DateTime newStartTime, DateTime newEndTime)
        {
            StartTime = newStartTime;
            EndTime = newEndTime;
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

        public bool Overlaps(Exam other)
        {
            return StartTime < other.EndTime && other.StartTime < EndTime;
        }

        public bool Overlaps(DateTime start, DateTime end)
        {
            return StartTime < end && start < EndTime;
        }
    }
}

// namespace ExamBooking.BusinessLogic{
//     /// Author: Sungeun Kim
//     //  <summary>
//     /// Represents an exam event.
//     /// This stores course details, scheduling time, and location
//     /// </summary>
//     public class Exam
//     {
//         // Unique identifier for the exam
//         public int ExamID { get; set; }

//         public string EventTitle { get; set; }

//         public string EventDescription { get; set; }

//         // Course associated with the exam
//         public string CourseCode { get; set; }

//         public int Section {get; set; }

//         public string CourseName { get; set; }

//         // Instructor name
//         public string Instructor { get; set; }

//         public int NumberOfStudents { get; set; }

//         // Exam location
//         public string Location { get; set; }

//         public DateTime Date { get; set; }

//         // Exam start time
//         public DateTime StartTime { get; set; }

//         // Exam end time
//         public DateTime EndTime { get; set; }

//         public List<User> Attendees { get; set; }
//         //These properties will be used for the extra feature of events:
//         //public List<Teacher/Admin> RequiredStaff { get; set; }
//         public List<Resource> RequiredResources { get; set; }


//         // List of students registered for the exam
//         //public List<string> RegisteredStudents { get; set; }

//         /// <summary>
//         /// Constructor to initialize an exam event
//         /// </summary>
//         public Exam(int examId, string courseCode, string eventTitle, string eventDescription,  int section, string courseName, string instructor, int numberOfStudents, string location, DateTime date, DateTime startTime, DateTime endTime) 
//         {
//             ExamID = examId;
//             CourseCode = courseCode;
//             EventTitle = eventTitle;
//             EventDescription = eventDescription;
//             Section = section;
//             CourseName = courseName;
//             Instructor = instructor;
//             NumberOfStudents = numberOfStudents;
//             Location = location;
//             Date = date;
//             StartTime = startTime;
//             EndTime = endTime;
//             Attendees = new List<User>();
//             RequiredResources = new List<Resource>();
//         }

//         public override string ToString(){
//          return $"Exam ID: {ExamID}\n" +
//                $"Course Code: {CourseCode}\n" +
//                $"Section: {Section}\n" +
//                $"Course Name: {CourseName}\n" +
//                $"Instructor: {Instructor}\n" +
//                $"Number of Students: {NumberOfStudents}\n" +
//                $"Location: {Location}\n" +
//                $"Date: {Date.ToString("yyyy-MM-dd")}\n" +
//                $"Start Time: {StartTime.ToString("HH:mm")}\n" +
//                $"End Time: {EndTime.ToString("HH:mm")}";
//         }

//         public void AddAttendee(User user){
//             if(!Attendees.Contains(user)){
//                 Attendees.Add(user);
//             }
//         }

//         public void RemoveAttendee(User user){
//             if(!Attendees.Contains(user)){
//                 Attendees.Remove(user);
//             }
//         }

//         public void AddResource(Resource resource){
//             if (!RequiredResources.Contains(resource)){
//                 RequiredResources.Add(resource);
//                 resource.Reserve(this);
//             }
//         }

//         public void RemoveResource(Resource resource){
//             if (!RequiredResources.Contains(resource)){
//                 RequiredResources.Remove(resource);
//                 resource.Release(this);
//             }
//         }

//         public void UpdateTime(DateTime newStartTime, DateTime newEndTime){
//             StartTime = newStartTime;
//             EndTime = newEndTime;
//         }




//         /// <summary>
//         /// Registers a student for the exam
//         /// </summary>
//         public void RegisterStudent(string studentID)
//         {
//             // !!TODO: Implement student registration logic!!
//         }

//         /// <summary>
//         /// Removes a student from the exam
//         /// </summary>
//         public void RemoveStudent(string studentID)
//         {
//             // !!TODO: Implement student remove logic!!
//         }
//     }
// }

