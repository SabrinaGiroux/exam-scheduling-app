namespace ExamBooking.BusinessLogic
{
    /// Author: Sungeun Kim 
    // <summary>
    /// Represents a student user, and inherits from User class and includes program specific data
    /// </summary>
    public class Student : User
    {
        // Student's program
        public string Program { get; set; }

        /// <summary>
        /// Constructor for creating a student
        /// </summary>
        public Student(int userID, string username, string name, int age, string pronouns, string program, string password)
            : base(userID, username, name, age, pronouns, "", password)
        {
            this.Program = program;
        
        }

        /// <summary>
        /// Updates student's program
        /// </summary>
        public void UpdateProgram(string newProgram){
            this.Program = newProgram;
        }
    }
}
