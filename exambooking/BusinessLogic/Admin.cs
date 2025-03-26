namespace ExamBooking.BusinessLogic
{
    public class Admin : User{

        public Admin(int userID, string username, string name, int age, string pronouns, string[] workingHours, string password)
            : base(userID, username, name, age, pronouns, "", password){
                
        }
    }
}