using ExamBooking.BusinessLogic;
namespace ExamBooking.Data;

public class ExamCSVImporter : ICSVImporter<Exam>
{

    public string filePath;

    public ExamCSVImporter(string csvPath)
    {
        this.filePath = csvPath;

        // Create file if it doesn't exist
        if (!File.Exists(filePath))
        {
            using (File.Create(filePath)) { }
        }
    }

    public List<Exam> ReadFromCSV()
    {

        List<Exam> exams = new List<Exam>();

        string[] lines = File.ReadAllLines(filePath);

        if (lines.Length > 0)
        {
            for (int i = 0; i < lines.Length; i++)
            {
                string[] fields = lines[i].Split(",");

                Exam? newExam = formatExam(fields);

                // If a user was successfully created, add them to the list
                if (newExam != null)
                {
                    exams.Add(newExam);
                }
            }
        }

        return exams;
    }

    public void WriteToCSV(List<Exam> records)
    {

        List<String> lines = new List<string>();
        // Add a line for each User 
        foreach (Exam exam in records)
        {

            lines.Add($"{exam.ExamID}, {exam.EventTitle}, {exam.EventDescription}, {exam.Date}, {exam.StartTime}, {exam.EndTime}");


            // Write the lines back to the CSV file
            File.WriteAllLines(filePath, lines);
        }
        File.WriteAllLines(filePath, lines);
    }

    private Exam? formatExam(string[] fields)
    {
        // Trim whitespace from each field
        for (int j = 0; j < fields.Length; j++)
        {
            fields[j] = fields[j].Trim();
        }
        Exam newExam = new Exam(int.Parse(fields[0]), fields[1], fields[2], DateTime.Parse(fields[3]), DateTime.Parse(fields[4]), DateTime.Parse(fields[5]));

        // Check role field to see whether to create user or teacher
       
        // else if (userRole == "Admin")
        // {
        //     // Convert saved working hours to an array
        //     // fields[0]: id, [1]: username, [2]: name, [3]: age, [4]: pronouns, [6]: workingHours, [7]: password
        //     string[] workingHours = fields[6].Split(',');
        //     newUser = new Admin(Convert.ToInt32(fields[0]), fields[1], fields[2], Convert.ToInt32(fields[3]), fields[4], workingHours, fields[7], new ResourceManager(new List<Resource>()));
        // }
        return newExam;
    }
}