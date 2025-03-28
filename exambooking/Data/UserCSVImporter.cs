using ExamBooking.BusinessLogic;

namespace ExamBooking.Data
{
    public class UserCSVImporter : ICSVImporter<User>
    {

        public string filePath;

        public UserCSVImporter(string csvPath)
        {
            this.filePath = csvPath;

            // Create file if it doesn't exist
            if (!File.Exists(filePath))
            {
                using (File.Create(filePath)) { }
            }
        }

        public List<User> ReadCSVFile()
        {

            List<User> users = new List<User>();

            string[] lines = File.ReadAllLines(filePath);

            if (lines.Length > 0)
            {
                for (int i = 0; i < lines.Length; i++)
                {
                    string[] fields = lines[i].Split(",");

                    User? newUser = formatUser(fields);

                    // If a user was successfully created, add them to the list
                    if (newUser != null)
                    {
                        users.Add(newUser);
                    }
                }
            }

            return users;
        }

        public void WriteToCSV(List<User> records)
        {

            List<String> lines = new List<string>();
            // Add a line for each User 
            foreach (User r in records)
            {
                // Add lines depending on if the user is a student or teacher
                if (r.Role == "Student")
                {
                    Student s = (Student)r;
                    lines.Add($"{s.UserID}, {s.Username}, {s.Name}, {s.Age}, {s.Pronouns}, {r.Role}, {s.Program}, {s.HashedPassword}");
                }
                else if (r.Role == "Teacher")
                {
                    Teacher t = (Teacher)r;
                    lines.Add($"{t.UserID}, {t.Username}, {t.Name}, {t.Age}, {t.Pronouns}, {r.Role}, {t.HashedPassword}");
                }
                else if (r.Role == "Admin")
                {
                    Admin a = (Admin)r;
                    string workingHours = string.Join(",", a.WorkingHours);
                    lines.Add($"{a.UserID},{a.Username},{a.Name},{a.Age},{a.Pronouns},{r.Role},{workingHours},{a.HashedPassword}");
                }
            }
            File.WriteAllLines(filePath, lines);
        }

        private User? formatUser(string[] fields)
        {
            // Trim whitespace from each field
            for (int j = 0; j < fields.Length; j++)
            {
                fields[j] = fields[j].Trim();
            }

            // Check role field to see whether to create user or teacher
            User? newUser = null;
            string userRole = fields[5];

            if (userRole == "Student")
            {
                // fields[0]: id, [1]: username, [2]: name, [3]: age, [4]: pronouns, [6]: program, [7]: password
                newUser = new Student(Convert.ToInt32(fields[0]), fields[1], fields[2], Convert.ToInt32(fields[3]), fields[4], fields[6], fields[7]);
            }
            else if (userRole == "Teacher")
            {
                // fields[0]: id, [1]: username, [2]: name, [3]: age, [4]: pronouns, [7]: password (no extra field used)
                string[] workingHours = fields[6].Split(',');
                newUser = new Teacher(Convert.ToInt32(fields[0]), fields[1], fields[2], Convert.ToInt32(fields[3]), fields[4], workingHours, fields[7]);
            }
            else if (userRole == "Admin")
            {
                // Convert saved working hours to an array
                // fields[0]: id, [1]: username, [2]: name, [3]: age, [4]: pronouns, [6]: workingHours, [7]: password
                string[] workingHours = fields[6].Split(',');

                newUser = new Admin(Convert.ToInt32(fields[0]), fields[1], fields[2], Convert.ToInt32(fields[3]), fields[4], workingHours, fields[7], new ResourceManager([]));
            }
            return newUser;
        }
    }
}