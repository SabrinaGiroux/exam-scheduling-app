using System.Runtime.InteropServices;
using ExamBooking.BusinessLogic;
using ExamBooking.Data;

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
                lines.Add($"{t.UserID}, {t.Username}, {t.Name}, {t.Age}, {t.Pronouns}, {r.Role}, {t.WorkingHours}, {t.HashedPassword}");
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
            newUser = new Student(Convert.ToInt32(fields[0]), fields[1], fields[2], Convert.ToInt32(fields[3]), fields[4], fields[6], fields[7]);
        }
        else if (userRole == "Teacher")
        {
            // Convert saved working hours to an array
            string[] workingHours = fields[6].Split(",");

            newUser = new Teacher(Convert.ToInt32(fields[0]), fields[1], fields[2], Convert.ToInt32(fields[3]), fields[4], workingHours, fields[7]);
        }
        return newUser;
    }
}