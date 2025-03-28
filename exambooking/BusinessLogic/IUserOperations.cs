namespace ExamBooking.BusinessLogic
{
    /// Sungeun & Zoi
    // <summary>
    /// This interface defining operations related to user management
    ///</summary>
    public interface IUserOperations
    {
        // method to validates user credentials
        bool Authenticate(string password);

        //update user profile attributes
        void UpdateProfile(string? newName = null, string? newPronouns = null, int newAge = 0,
                           string? newUsername = null, string? newPassword = null, string? newDescription = null);

<<<<<<< HEAD
        void DeleteAccount();
        
=======
        void DeleteAccount(string userName);

>>>>>>> e72e45a4a53b1d3659cb97846c12360aaf26bb96
        void AddExam(Exam examToAdd);

        void RemoveExam(Exam examToRemove);
    }

}
