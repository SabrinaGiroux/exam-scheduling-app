using ExamBooking.BusinessLogic.Users;

namespace ExamBooking.BusinessLogic
{
    ///Author: Sungeun Kim 
    // <summary>
    /// This class manages actions specific to Teacher users, such as managing exams and associated resources.
    /// </summary>
    public class TeacherActions : UserActions
    {
        private readonly Teacher _teacher;

        private readonly ResourceManager _resourceManager;

        //Initializes new TeacherActions
        public TeacherActions(Teacher teacher, ExamManager examManager, UserManager userManager, ResourceManager resourceManager) : base(teacher, examManager, userManager)
        {
            _teacher = teacher ?? throw new ArgumentNullException(nameof(teacher));
            _resourceManager = resourceManager ?? throw new ArgumentNullException(nameof(resourceManager));
        }


        /// <summary>
        /// Displays all resources for a specific exam the teacher is managing
        /// </summary>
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

        /// <summary>
        ///teacher to add one or more resources to a selected exam
        /// </summary>
        public void AddMultipleResourcesToExam()
        {
            var exam = PromptExamSelection();
            if (exam == null) return;

            while (ShouldContinueAdding())
            {
                var resource = CreateResourceFromInput();
                if (resource != null)
                {
                    AddResourceToExam(exam, resource);
                    NotifyResourceAdded(resource, exam);
                }
            }
        //     var exam = PromptExamSelection();
        //     if (exam == null) return;

        //     bool adding = true;
        //     while (adding)
        //     {
        //         Console.WriteLine("\n--- Add New Resource ---");
        //         Console.Write("Name: ");
        //         var name = Console.ReadLine();

        //         Console.Write("Type (Reusable/Consumable): ");
        //         var type = Console.ReadLine();

        //         Console.Write("Quantity: ");
        //         if (!int.TryParse(Console.ReadLine(), out int quantity) || quantity <= 0)
        //         {
        //             Console.WriteLine("Invalid quantity.");
        //             continue;
        //         }

        //         Console.Write("Category: ");
        //         var category = Console.ReadLine();

        //         Console.Write("Capacity (leave blank if not applicable): ");
        //         var capacityStr = Console.ReadLine();
        //         int? capacity = string.IsNullOrWhiteSpace(capacityStr) ? null : int.Parse(capacityStr);

        //         var expiry = PromptExpiryDate();

        //         var resource = new GenericResource(name, type, quantity, true, category, capacity, expiry);
        //         _resourceManager.AddResource(resource, _teacher);
        //         _examManager.AddResourceToExam(exam.ExamID, resource);

        //         Console.WriteLine($"Resource '{name}' added successfully to Exam {exam.EventTitle}.");

        //         Console.Write("\nDo you want to add another resource? (y/n): ");
        //         var response = Console.ReadLine()?.Trim().ToLower();
        //         adding = (response == "y");
        //     }
        // }

        // /// <summary>
        // ///Updates an existing resource associated with a selected exam
        // /// </summary>
        // public void UpdateResourceForExam()
        // {
        //     var exam = PromptExamSelection();
        //     if (exam == null) return;

        //     var resources = _resourceManager.GetResourcesForExam(exam.ExamID);
        //     if (resources.Count == 0)
        //     {
        //         Console.WriteLine("No resources found for this exam.");
        //         return;
        //     }

        //     Console.Write("Enter ResourceID to update: ");
        //     if (!int.TryParse(Console.ReadLine(), out int id))
        //     {
        //         Console.WriteLine("Invalid ID.");
        //         return;
        //     }

        //     var res = resources.FirstOrDefault(r => r.ResourceID == id);
        //     if (res == null)
        //     {
        //         Console.WriteLine("Resource not found in this exam.");
        //         return;
        //     }

        //     Console.WriteLine("Leave field blank to keep existing value.");
        //     Console.Write($"New name (current: {res.Name}): ");
        //     var name = Console.ReadLine();
        //     Console.Write($"New quantity (current: {res.Quantity}): ");
        //     var qtyStr = Console.ReadLine();
        //     Console.Write($"New capacity (current: {res.Capacity}): ");
        //     var capStr = Console.ReadLine();

        //     if (!string.IsNullOrWhiteSpace(name)) res.Name = name;
        //     if (int.TryParse(qtyStr, out var newQty)) res.Quantity = newQty;
        //     if (int.TryParse(capStr, out var newCap)) res.Capacity = newCap;

        //     _resourceManager.UpdateResource(res);
        //     Console.WriteLine("Resource updated.");
        }
        private bool ShouldContinueAdding()
        {
            Console.Write("\nAdd another resource? (y/n): ");
            return Console.ReadLine()?.Trim().Equals("y", StringComparison.OrdinalIgnoreCase) ?? false;
        }
        private GenericResource? CreateResourceFromInput()
        {
            try
            {
                Console.WriteLine("\n--- Add New Resource ---");
                return new GenericResource(
                        GetRequiredInput("Name: "),
                        GetRequiredInput("Type (Reusable/Consumable): "),
                        GetPositiveInteger("Quantity: "),
                        true,
                        GetRequiredInput("Category: "),
                        GetOptionalInteger("Capacity (leave blank if not applicable): "),
                        GetOptionalDate("Expiry date (yyyy-MM-dd or blank if none): ")
                );
            }
            catch (InvalidOperationException ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
                return null;
            }
        }
        private string GetRequiredInput(string prompt)
        {
            Console.Write(prompt);
            var input = Console.ReadLine()?.Trim();
            return string.IsNullOrWhiteSpace(input) 
                ? throw new InvalidOperationException("This field is required")
                : input;
        }

        private int GetPositiveInteger(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                if (int.TryParse(Console.ReadLine(), out int result) && result > 0)
                    return result;
                Console.WriteLine("Please enter a valid positive number.");
            }
        }

        private int? GetOptionalInteger(string prompt)
        {
            Console.Write(prompt);
            var input = Console.ReadLine()?.Trim();
            return string.IsNullOrWhiteSpace(input) 
            ? null 
            : int.TryParse(input, out int result) ? result : null;
        }

        private DateTime GetOptionalDate(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                var input = Console.ReadLine()?.Trim();

                if (string.IsNullOrWhiteSpace(input)) 
                    return DateTime.Now;
        
                if (DateTime.TryParse(input, out DateTime result))
                    return result;
        
                Console.WriteLine("Please enter a valid date (yyyy-MM-dd) or leave blank.");
            }
    
        }
        private void AddResourceToExam(Exam exam, GenericResource resource){
            _resourceManager.AddResource(resource, _teacher);
            _examManager.AddResourceToExam(exam.ExamID, resource);
        }

        private void NotifyResourceAdded(GenericResource resource, Exam exam)
        {
            Console.WriteLine($"Resource '{resource.Name}' added successfully to Exam {exam.EventTitle}.");
        }
        /// <summary>
        /// removes a resource from a specific exam
        /// </summary>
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

        /// <summary>
        /// Prompts the teacher to select one of their own upcoming exams
        /// </summary>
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


        /// <summary>
        ///Updates a resource by ResourceID
        /// </summary>
        public void UpdateResourceForExam()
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

        /// <summary>
        /// Prompts for a resource expiry date or defaults to 1 year from today.
        /// </summary>
        protected DateTime PromptExpiryDate()
        {
            Console.Write("Enter expiry date (yyyy-MM-dd): ");
            if (DateTime.TryParse(Console.ReadLine(), out var dt)) return dt.ToUniversalTime();
            Console.WriteLine("Invalid input. Using 1 year from today.");
            return DateTime.UtcNow.AddYears(1);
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
        public override void ViewUserExams()
        {
            var involvedExams = _examManager.GetTeacherExams(_user.UserID, DateTime.Now, DateTime.Now.AddDays(32));

            if (involvedExams.Count == 0)
            {
                Console.WriteLine("You have no upcoming exams.");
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