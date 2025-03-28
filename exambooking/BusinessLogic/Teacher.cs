namespace ExamBooking.BusinessLogic
{
    /// Author: Sabrina
    // <summary>
    /// This class represents a teacher user in the system and inherits from User class and includes working hours for scheduling
    /// </summary>
    public class Teacher : User
    {
        // Array representing teacher's available hours
        // public string[] WorkingHours { get; set; }
        private List<WorkingHour> _workingHours;
        public Teacher(int userID, string username, string name, int age, string pronouns, string password)
            : base(userID, username, name, age, pronouns, "", password)
        {
            _workingHours = new List<WorkingHour>();
        }
        //Set Working Hours
        public void SetWorkingHours(DateTime start, DateTime end){
            _workingHours.Add(new WorkingHour(start,end));
        }
        //Remove working hours for teacher
        public void RemoveWorkingHours(DateTime start, DateTime end){
            WorkingHour verifyExistingWorkingHour = null;
            foreach(var workHours in _workingHours){
                if(workHours.StartDate == start && workHours.EndDate == end){
                    verifyExistingWorkingHour = workHours;
                    _workingHours.Remove(verifyExistingWorkingHour);
                }
            }
        }
        //Check if teacher is available
        public bool IsAvailable(DateTime time){
            foreach(var workingHour in _workingHours){
                if(time >= workingHour.StartDate && time <= workingHour.EndDate){
                    return true;
                }
            }
            return false;
        }

        // Returns a string representation of the teacher
        public override string ToString()
        {
            return base.ToString();
        }
    }
}
