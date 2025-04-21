using ExamBooking.BusinessLogic.Users;

namespace ExamBooking.BusinessLogic
{
    ///Author: Sungeun Kim 
    // <summary>
    /// This class manages actions specific to what Teacher users can do
    /// </summary>
    public class TeacherActions : UserActions
    {
        private readonly Teacher _teacher;
        // private readonly ExamManager _examManager;
        // private readonly UserManager _userManager;
        private readonly ResourceManager _resourceManager;

        //Initializes new TeacherActions
        // add in constructor: ResourceManager resourceManager
        public TeacherActions(Teacher teacher, ExamManager examManager, UserManager userManager, ResourceManager resourceManager) : base(teacher, examManager, userManager)
        {
            _teacher = teacher ?? throw new ArgumentNullException(nameof(teacher));
            // _examManager = examManager ?? throw new ArgumentNullException(nameof(examManager));
            // _userManager = userManager ?? throw new ArgumentNullException(nameof(userManager));
            _resourceManager = resourceManager ?? throw new ArgumentNullException(nameof(resourceManager));
        }


        // View all resources
        public void ViewResourcesForExam()
        {
            var exam = PromptExamSelection();
            if (exam == null) return;

            var resources = _resourceManager.GetResourcesForExam(exam.ExamID);
            if (resources.Count == 0)
            {
                Console.WriteLine("No resources found for this exam.");
                return;
            }

            foreach (var r in resources)
            {
                Console.WriteLine($"[{r.ResourceID}] {r.Name} | Type: {r.Type} | Qty: {r.Quantity} | Category: {r.Category} | Capacity: {r.Capacity} | Available: {r.IsAvailable}");
            }
        }

        //add a resource(s)
        public void AddMultipleResourcesToExam()
        {
            var exam = PromptExamSelection();
            if (exam == null) return;

            bool adding = true;
            while (adding)
            {
                Console.WriteLine("\n--- Add New Resource ---");
                Console.Write("Name: ");
                var name = Console.ReadLine();

                Console.Write("Type (Reusable/Consumable): ");
                var type = Console.ReadLine();

                Console.Write("Quantity: ");
                if (!int.TryParse(Console.ReadLine(), out int quantity) || quantity <= 0)
                {
                    Console.WriteLine("Invalid quantity.");
                    continue;
                }

                Console.Write("Category: ");
                var category = Console.ReadLine();

                Console.Write("Capacity (leave blank if not applicable): ");
                var capacityStr = Console.ReadLine();
                int? capacity = string.IsNullOrWhiteSpace(capacityStr) ? null : int.Parse(capacityStr);

                var expiry = PromptExpiryDate();

                var resource = new GenericResource(name, type, quantity, true, category, capacity, expiry);
                _resourceManager.AddResource(resource, _teacher);
                _examManager.AddResourceToExam(exam.ExamID, resource);

                Console.WriteLine($"Resource '{name}' added successfully to Exam {exam.EventTitle}.");

                Console.Write("\nDo you want to add another resource? (y/n): ");
                var response = Console.ReadLine()?.Trim().ToLower();
                adding = (response == "y");
            }
        }

        // Update resource
        public void UpdateResourceForExam()
        {
            var exam = PromptExamSelection();
            if (exam == null) return;

            var resources = _resourceManager.GetResourcesForExam(exam.ExamID);
            if (resources.Count == 0)
            {
                Console.WriteLine("No resources found for this exam.");
                return;
            }

            Console.Write("Enter ResourceID to update: ");
            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Console.WriteLine("Invalid ID.");
                return;
            }

            var res = resources.FirstOrDefault(r => r.ResourceID == id);
            if (res == null)
            {
                Console.WriteLine("Resource not found in this exam.");
                return;
            }

            Console.WriteLine("Leave field blank to keep existing value.");
            Console.Write($"New name (current: {res.Name}): ");
            var name = Console.ReadLine();
            Console.Write($"New quantity (current: {res.Quantity}): ");
            var qtyStr = Console.ReadLine();
            Console.Write($"New capacity (current: {res.Capacity}): ");
            var capStr = Console.ReadLine();

            if (!string.IsNullOrWhiteSpace(name)) res.Name = name;
            if (int.TryParse(qtyStr, out var newQty)) res.Quantity = newQty;
            if (int.TryParse(capStr, out var newCap)) res.Capacity = newCap;

            _resourceManager.UpdateResource(res);
            Console.WriteLine("Resource updated.");
        }

        // Remove multiple resources
        public void RemoveResourceFromExam()
        {
            var exam = PromptExamSelection();
            if (exam == null) return;

            var resources = _resourceManager.GetResourcesForExam(exam.ExamID);
            if (resources.Count == 0)
            {
                Console.WriteLine("No resources found for this exam.");
                return;
            }

            Console.Write("Enter Resource ID to remove: ");
            if (!int.TryParse(Console.ReadLine(), out int resourceId))
            {
                Console.WriteLine("Invalid ID.");
                return;
            }

            var resource = resources.FirstOrDefault(r => r.ResourceID == resourceId);
            if (resource == null)
            {
                Console.WriteLine("Resource not found in this exam.");
                return;
            }

            exam.ProvidedResources.Remove(resource);
            _resourceManager.RemoveResource(resourceId);
            Console.WriteLine($"Resource '{resource.Name}' removed successfully from Exam '{exam.EventTitle}'.");
        }

        private Exam? PromptExamSelection()
        {
            var exams = _examManager.GetTeacherExams(_teacher.UserID, DateTime.Now, DateTime.Now.AddDays(60));
            if (exams.Count == 0)
            {
                Console.WriteLine("You have no upcoming exams to manage resources for.");
                return null;
            }

            Console.WriteLine("Select an exam:");
            foreach (var e in exams)
            {
                Console.WriteLine($"[{e.ExamID}] {e.EventTitle} - {e.Date:yyyy-MM-dd}");
            }

            Console.Write("Enter exam ID: ");
            if (!int.TryParse(Console.ReadLine(), out int examId)) return null;

            return exams.FirstOrDefault(e => e.ExamID == examId);
        }


        // Update resource
        public void UpdateResource()
        {
            Console.Write("Enter ResourceID to update: ");
            int id = int.Parse(Console.ReadLine());
            var res = _resourceManager.GetResourceById(id);
            if (res == null)
            {
                Console.WriteLine("Resource not found.");
                return;
            }

            Console.WriteLine("Leave field blank to keep existing value.");
            Console.Write($"New name (current: {res.Name}): ");
            var name = Console.ReadLine();
            Console.Write($"New quantity (current: {res.Quantity}): ");
            var qtyStr = Console.ReadLine();
            Console.Write($"New capacity (current: {res.Capacity}): ");
            var capStr = Console.ReadLine();

            if (!string.IsNullOrWhiteSpace(name)) res.Name = name;
            if (int.TryParse(qtyStr, out var newQty)) res.Quantity = newQty;
            if (int.TryParse(capStr, out var newCap)) res.Capacity = newCap;

            _resourceManager.UpdateResource(res);
            Console.WriteLine("Resource updated.");
        }

        protected DateTime PromptExpiryDate()
        {
            Console.Write("Enter expiry date (yyyy-MM-dd): ");
            if (DateTime.TryParse(Console.ReadLine(), out var dt)) return dt.ToUniversalTime();
            Console.WriteLine("Invalid input. Using 1 year from today.");
            return DateTime.UtcNow.AddYears(1);
        }

        
        // Creates a new exam with specifed resources and quantities
        public void CreateExam(Exam exam, List<string> resourceIds, List<int> quantities, List<int> attendeeIds)
        {
            // Check if the teacher is availabl during the exam's time slot based on their WorkingHours
            //Uses Teacher.IsAvailable to verify the exam fit within the teacher's working hours
            if (!_teacher.IsAvailable(exam.StartTime, exam.EndTime))
                throw new InvalidOperationException("Teacher unavailable during this time");

            //validate resource ids & quantities match in count
            if (resourceIds == null || quantities == null || resourceIds.Count != quantities.Count)
                throw new ArgumentException("Resource ids & quantities must match in count and should not be null");

            // !!Check resource availability and book them and throwing exception if unavailable
            //if (!_resourceManager.BookMultipleResources(resourceIds, quantities))
            //    throw new InvalidOperationException("Required resources unavailable");

            // Initialize the exam's attendees list if it’s null
            exam.Attendees ??= new List<Student>();

            //Add attendees to the exam based on provided user ids and update their exam lists
            //for foreach lop: loop through attendeeIds, retrieves each user, and then adds them to the exam
            foreach (var id in attendeeIds)
            {
                // Using GetUserByUsername with id as a string
                var user = _userManager.GetUserByUsername(id.ToString());
                if (user != null)
                {
                    //Add user to exam’s attendees
                    exam.Attendees.Add((Student)user);
                    // Add exam to user’s participating exams
                    user.AddExam(exam);
                }
            }

            //  add exam to ExamManager
            // Note: temporarily commented out to build
            // _examManager.AddExam(exam);
        }

        // deletes a user from the system by their id
        public void DeleteUser(int userId)
        {
            //Retrieve the user by id by calling GetUserByUsername with id as string 
            var user = _userManager.GetUserByUsername(userId.ToString());

            // Delete the user from storage if found by calling UserManager.DeleteUser
            if (user != null)
                _userManager.DeleteUser(user.UserID);
        }


        // Override UserAction method to show teacher exam specifically
        public override void ViewUserExams(){
            var involvedExams = _examManager.GetTeacherExams(_user.UserID, DateTime.Now, DateTime.Now.AddDays(32));
            
            if (involvedExams.Count == 0)
            {
                Console.WriteLine("You have no upcoming exams to supervise.");
            }

            else
            {
                foreach (var exam in involvedExams)
                {
                    // use List<Exam> instead of individual Exam.ToString() 
                    Console.WriteLine(exam);
                    Console.WriteLine("------------------------------------");
                }
            }
        }

    }
}