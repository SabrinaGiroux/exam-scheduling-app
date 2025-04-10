using System.Collections.Generic;
using System.IO;

using ExamBooking.BusinessLogic;
using ExamBooking.Data;


namespace ExamBooking.Data
{
    /// author: SungeunKim
    /// 3/20/2025
    /// <summary>
    /// Implements ICSVImporter and handles reading and writing resource data to and from a csv file
    /// </summary>
    public class ResourceCSVImporter : ICSVImporter<Resource>
    {
        private readonly string filePath;

        // Constructor with path to the resource csv file
        // <param>csvPath: path to the resource csv file </param>
        public ResourceCSVImporter(string csvPath)
        {
            filePath = csvPath;
        }

        // Reads all resources from the CSV file
        // <returns> A list of resources </returns>
        public List<Resource> ReadFromCSV()
        {
            var resources = new List<Resource>();

            if (!File.Exists(filePath))
            {
                return resources;
            }

            string[] lines = File.ReadAllLines(filePath);

            // Read all the lines one by one in the csv file
            // Skip the first line (header)
            for (int i = 1; i < lines.Length; i++)
            {
                var fields = lines[i].Split(',');
                if (fields.Length < 7)
                {
                    continue;
                }
                int id = int.Parse(fields[0]);
                string name = fields[1];
                string type = fields[2];
                int quantity = int.Parse(fields[3]);
                bool isAvailable = bool.Parse(fields[4]);
                string category = fields[5];
                int? capacity = string.IsNullOrWhiteSpace(fields[6]) ? null : int.Parse(fields[6]);

                // Dummy values for required fields
                DateTime dummyExpiry = DateTime.Now.AddYears(1);
                Teacher dummyTeacher = new Teacher(0, "staff", "Staff", 30, "he/him", new[] { "08:00-17:00" }, "dummyPassword", new ResourceManager());

                // Create ExaminationRoom with full constructor
                var room = new ExaminationRoom(id, name, type, quantity, isAvailable, category, capacity, dummyExpiry, dummyTeacher);
                resources.Add(room);
            }

            return resources;
        }

        // Writes a list of resources back to the csv file
        // <param> resources: List of resources to write </param>
        public void WriteToCSV(List<Resource> records)
        {
            var lines = new List<string>
            {
                "id,name,type,quantity,availability,category,capacity"
            };

            foreach (var r in records)
            {
                lines.Add($"{r.ResourceID},{r.Name},{r.Type},{r.Quantity},{r.IsAvailable},{r.Category},{r.Capacity}");
            }

            File.WriteAllLines(filePath, lines);
        }
    }
}
