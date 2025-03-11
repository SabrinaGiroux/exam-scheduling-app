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
        public Student(string userID, string username, string name, int age, string pronouns, string program)
            : base(userID, username, name, age, pronouns, "")
        {
            // !!TODO: Initialize student specific properties!!
        }

        /// <summary>
        /// Authenticates the student with a password
        /// </summary>
        public override bool Authenticate(string password)
        {
            // !!TODO: Implement authentication logic --> password hashing!!
            return false;
        }
    }
}
