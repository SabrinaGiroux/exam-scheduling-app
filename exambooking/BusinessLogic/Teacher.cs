namespace ExamBooking.BusinessLogic
{
    /// Author: SungeunKim 
    // <summary>
    /// This class represents a teacher user in the system and inherits from User class and includes working hours for scheduling
    /// </summary>
    public class Teacher : User
    {
        // Array representing teacher's available hours
        public string[] WorkingHours { get; set; }

        public Teacher(string userID, string username, string name, int age, string pronouns, string[] workingHours)
            : base(userID, username, name, age, pronouns, "")
        {
            // !!TODO: Initialize teacher specific properties!!
        }

        public override bool Authenticate(string password)
        {
            //!!TODo: Implement authentication logic!!
            return false;
        }
    }
}
