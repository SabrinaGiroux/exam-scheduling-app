using ExamBooking.DataAccess;

namespace ExamBooking.BusinessLogic
{
    public class TestApplication {
        private static User? currentUser;

        public static void Main(){
            Console.WriteLine("1 to login, 2 to register");

            string? choice = Console.ReadLine();

            if (choice != null) {
                choice = choice.Trim();
            }

            if (choice == "1") {
                int userId = Convert.ToInt32(Console.ReadLine());
                string username = Console.ReadLine();
                string name = Console.ReadLine();
                int age = Convert.ToInt32(Console.ReadLine());


                bool userLogin = UserManager.RegisterUser(2504937, "testUser", "sam", 20, "he/him", "Student", "hello");
            
                Console.WriteLine(userLogin);
            }
            else if (choice == "2") {
                currentUser = UserManager.Login("testUser", "hello");

                if (currentUser != null) {
                    Console.WriteLine($"Hi {currentUser.Name}, you were logged in!");
                }
            }

            else {
                Console.WriteLine("Try again");
            }
        }
    }

}
