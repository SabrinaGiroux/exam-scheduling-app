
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

        //Array of working hours. for example, "08:30-11:30", "13:00-16:00", "16:00-18:00"
        public string WorkingHours { get; set; }

        public List<Exam> Exams {get; set;}

        public Teacher() { }

        public Teacher(int userID, string username, string name, int age, string pronouns, string[] workingHours, string hashedPassword)
            : base(userID, username, name, age, pronouns, "", "Teacher", hashedPassword)
        {
            this.WorkingHours = string.Join(",", workingHours);

            // if (resourceManager == null)
            // {
            //     throw new ArgumentNullException(nameof(resourceManager));
            // }
            // !!TODO: Figure out how to map objects in EF database. Having resource manager in the constructor
            // currently causes an error

            /* !!!! COMMENTED!!!!
            _resourceManager = new ResourceManager();
            if (resourceManager == null)
            {
                throw new ArgumentNullException(nameof(resourceManager));
            }
            _resourceManager = resourceManager;
            */
        }

        /* !! TO REMOVE: method below added for successful build */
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
        public void ValidateExamTime(DateTime examStart, int durationMinutes)
        {
            var examEnd = examStart.AddMinutes(durationMinutes);
            
            if (!IsAvailable(examStart, examEnd))
            {
                throw new ArgumentException(
                    $"Exam scheduled from {examStart.TimeOfDay} to {examEnd.TimeOfDay} " +
                    $"is outside teacher's working hours ({WorkingHours})");
            }
        }
        private void ValidateWorkingHours(string[] workingHours)
        {
            foreach (var slot in workingHours)
            {
                var times = slot.Split('-');
                if (times.Length != 2){
                    throw new ArgumentException($"Invalid working hours format: {slot}");
                }
                if (!TimeSpan.TryParse(times[0], out _) || !TimeSpan.TryParse(times[1], out _)){
                    throw new ArgumentException($"Invalid time format in: {slot}");
                }
            }
        }
    
        /* !!!! COMMENTED!!!!
        //Checks if the admin is available during a time range
        public bool IsAvailable(DateTime start, DateTime end)
        {
            //Iterate through working hours
            foreach (var hour in WorkingHours)
            {
                var parts = hour.Split('-');

                //Parse start and end times for each slot
                var workStart = TimeSpan.Parse(parts[0]);
                var workEnd = TimeSpan.Parse(parts[1]);

                // Use TimeOfDay function (returns the current date and time as a formatted string --from learn.microsoft,com)
                // to check if the given time range fits within any slot
                if (start.TimeOfDay >= workStart && end.TimeOfDay <= workEnd)
                {
                    return true;
                }
            }
            return false;
        }

        //Adds a resource to the system
        // public void AddResource(Resource resource)
        // {
        //     _resourceManager.AddResource(resource);
        // }

        /// <summary>
        /// Updates a teacher's working hours
        /// </summary>
        public void UpdateWorkingHours(string newWorkingHoursStr)
        {
            // Convert  working hours to an array
            string[] newWorkingHours = newWorkingHoursStr.Split(",");
            this.WorkingHours = newWorkingHours;
        }

        // string representation including base class' string representation + working hours
        public override string ToString()
        {
            return $"{base.ToString()}, Working Hours: {string.Join(", ", WorkingHours)}";

        }
        */
    }
}