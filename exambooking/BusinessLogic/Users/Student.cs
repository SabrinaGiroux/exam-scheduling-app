using ExamBooking.BusinessLogic.Users;

namespace ExamBooking.BusinessLogic.Users
{
    /// Author: Sungeun & Sabrina
    // <summary>
    /// Represents a student user, and inherits from User class and includes program specific data
    /// </summary>
    public class Student : User
    {
        // Student's program
        public string Program { get; set; }

        public Student() { }

        //List of exams the student is participating in
        public List<Exam> ParticipatingExams { get; set; } = new();

        /// <summary>
        /// Constructor for creating a student
        /// </summary>
        public Student(int userID, string username, string name, int age, string pronouns, string description, string password, string program)
            : base(userID, username, name, age, pronouns, description, "Student", password)
        {
            // use this method: IsNullOrWhiteSpace to check if program is null, empty, or consists only of white space characters -- from learn.microsoft.com
            if (string.IsNullOrWhiteSpace(program)) throw new ArgumentException("Program should not be empty");
            Program = program;

        }

        // string representation including base class' string representation + the program
        public override string ToString()
        {
            return $"{base.ToString()}, Program: {Program}";
        }

        /*!!! COMMENTED
        /// <summary>
        /// Updates student's program
        /// </summary>
        public void UpdateProgram(string newProgram)
        {
            this.Program = newProgram;
        }
        */
    }
}
