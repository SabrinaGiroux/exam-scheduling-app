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

        public Teacher(int userID, string username, string name, int age, string pronouns, string[] workingHours, string password)
            : base(userID, username, name, age, pronouns, "", password)
        {
        }

        // Returns a string representation of the teacher
        public override string ToString()
        {
            return base.ToString();
        }
    }
}
