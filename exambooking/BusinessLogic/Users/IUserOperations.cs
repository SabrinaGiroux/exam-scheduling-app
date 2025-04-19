using ExamBooking.Data;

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

        void DeleteAccount(ExamBookingContext context);

        // void AddExam(Exam examToAdd);

        // void RemoveExam(Exam examToRemove);
    }

}
