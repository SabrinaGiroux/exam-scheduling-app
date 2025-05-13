
namespace ExamBooking.BusinessLogic.Users
{
    /// Author: Sabrina
    // <summary>
    /// This class represents a teacher user in the system and inherits from User class and includes working hours for scheduling
    /// </summary>
    public class Teacher : User
    {
        //!!!COMMENTED!!!!
        //internal readonly ResourceManager _resourceManager;

        //Comma-separated working hour ranges & this is used to determine teacher availability for exam scheduling.
        public string WorkingHours { get; set; }

        // List of exams this teacher is responsible for
        public List<Exam> Exams { get; set; }

        // Parameterless constructor for EF
        public Teacher() { }

        // Constructor for creating a teacher with specified properties.
        public Teacher(string username, string name, int age, string pronouns, string description, string[] workingHours, string hashedPassword)
            : base(username, name, age, pronouns, description, "Teacher", hashedPassword)
        {
            this.WorkingHours = string.Join(",", workingHours);
        }

        // Checks if the teacher is available within a given time range based on working hours
        public bool IsAvailable(DateTime start, DateTime end)
        {
            //throw new ArgumentException("replace IsAvailable method in Teacher!");
            foreach (var slot in WorkingHours.Split(','))
            {
                var times = slot.Split('-');
                if (times.Length != 2) continue;

                var workStart = TimeSpan.Parse(times[0]);
                var workEnd = TimeSpan.Parse(times[1]);

                if (start.TimeOfDay >= workStart && end.TimeOfDay <= workEnd)
                    return true;
            }
            return false;
        }
    }
}