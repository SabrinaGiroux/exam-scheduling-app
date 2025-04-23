using ExamBooking.BusinessLogic.Users;
using ExamBooking.Data;

namespace ExamBooking.BusinessLogic
{
    /// <summary>
    /// Manages actions specific to Student users, such as registering for exams,
    /// viewing their exams, and booking exam resources
    /// </summary>
    public class StudentActions : UserActions
    {
        private readonly Student student;

        // initializes a StudentActions
        public StudentActions(Student s, ExamManager examManager, UserManager userManager) : base(s, examManager, userManager)
        {
            //Validate student and examManager are not null
            student = s ?? throw new ArgumentNullException(nameof(s));
            // _examManager = examManager ?? throw new ArgumentNullException(nameof(examManager));
        }

        /// <summary>
        /// Registers the student for an exam if not already registered
        /// </summary>
        public void RegisterForExam(int examId)
        {
            var exam = _examManager.ViewExam(examId) ?? throw new ArgumentException("ERROR: Exam not found");
    
            if (IsStudentRegistered(exam, student)){
                return;
            }
            RegisterStudentForExam(exam, examId, student);
            // //Retrieve exam by id
            // var exam = _examManager.ViewExam(examId);

            // //Check if exam exists
            // if (exam == null)
            // {
            //     throw new ArgumentException("ERROR: Exam not found");
            // }
            // //Check if student is already registered
            // bool isRegistered = false;
            // if (exam.Attendees != null)
            // {
            //     foreach (var user in exam.Attendees)
            //     {
            //         if (user.UserID == student.UserID)
            //         {
            //             isRegistered = true;
            //             break;
            //         }
            //     }
            // }
            // if (isRegistered)
            // {
            //     return;
            // }

            // //Add exam to student's list and student to exam's attendees
            // student.AddExam(exam);
            // if (exam.Attendees == null)
            // {
            //     exam.Attendees = new List<Student>();
            // }
            // _examManager.AddAttendee(examId, student);
        }
        private bool IsStudentRegistered(Exam exam, Student student){
            return exam.Attendees?.Any(u => u.UserID == student.UserID) ?? false;
        }

        private void RegisterStudentForExam(Exam exam, int examId, Student student){
            student.AddExam(exam);
            exam.Attendees ??= new List<Student>();
            _examManager.AddAttendee(examId, student);
        }

        /// <summary>
        /// Unregisters the student from the specified exam
        /// </summary>
        public void RemoveExamRegistration(int examId)
        {
            var exam = _examManager.ViewExam(examId) ?? throw new ArgumentException("ERROR: Exam not found");
    
            if (!TryRemoveStudentFromExam(exam, student)){
                throw new ArgumentException("ERROR: Student is not registered for this exam");
            }
            student.RemoveExam(exam);
            // var exam = _examManager.ViewExam(examId);

            // if (exam == null)
            // {
            //     throw new ArgumentException("ERROR: Exam not found");
            // }

            // // Check if the student is participating in the exam
            // bool isRegistered = false;
            // if (exam.Attendees != null)
            // {
            //     foreach (var user in exam.Attendees)
            //     {
            //         if (user.UserID == student.UserID)
            //         {
            //             isRegistered = true;
            //             // Remove the student from the exam's attendees list
            //             exam.Attendees.Remove(user);
            //             break;
            //         }
            //     }
            // }

            // // If the student is not registered, throw an exception
            // if (!isRegistered)
            // {
            //     throw new ArgumentException("ERROR: Student is not registered for this exam");
            // }

            // // Remove the exam from the student's list of participating exams
            // student.RemoveExam(exam);
        }
        private bool TryRemoveStudentFromExam(Exam exam, Student student){
            var attendee = exam.Attendees?.FirstOrDefault(u => u.UserID == student.UserID);
            if (attendee == null) return false;
    
            exam.Attendees?.Remove(attendee);
            return true;
        }

        /// <summary>
        /// Displays all non-room resources assigned to the student's registered exams
        /// </summary>
        public void ViewResourcesForExam(ResourceManager resourceManager)
        {
            var upcomingExams = GetUpcomingStudentExams();
            if (NoExamsFound(upcomingExams)) return;

            foreach (var exam in upcomingExams){
                DisplayExamHeader(exam);
                DisplayExamResources(resourceManager, exam);
            }
            // var studentExams = _examManager.GetStudentExams(student, DateTime.Now, DateTime.Now.AddDays(72));
            // if (studentExams.Count == 0)
            // {
            //     Console.WriteLine("You are not registered for any upcoming exams.");
            //     return;
            // }

            // foreach (var exam in studentExams)
            // {
            //     Console.WriteLine($"\nExam ID: {exam.ExamID}");
            //     Console.WriteLine($"Event Title: {exam.EventTitle}");
            //     Console.WriteLine("Provided Resources:");

            //     var resources = resourceManager.GetResourcesForExam(exam.ExamID);
            //     var nonRoomResources = resources
            //         .Where(r => r.GetType().Name != "ExaminationRoom")
            //         .ToList();

            //     if (nonRoomResources.Count == 0)
            //     {
            //         Console.WriteLine("Not assigned yet.");
            //     }
            //     else
            //     {
            //         foreach (var res in nonRoomResources)
            //         {
            //             Console.WriteLine($"  - {res.Name} | Category: {res.Category} | Type: {res.Type} | Quantity: {res.Quantity}");
            //         }
            //     }
            // }
        }
        private List<Exam> GetUpcomingStudentExams(){
            return _examManager.GetStudentExams(student, DateTime.Now, DateTime.Now.AddDays(72));
        }

        private bool NoExamsFound(List<Exam> exams){
            if (exams.Count != 0) return false;
            Console.WriteLine("You are not registered for any upcoming exams.");
            return true;
        }

        private void DisplayExamHeader(Exam exam){
            Console.WriteLine($"\nExam ID: {exam.ExamID}");
            Console.WriteLine($"Event Title: {exam.EventTitle}");
            Console.WriteLine("Provided Resources:");
        }

        private void DisplayExamResources(ResourceManager resourceManager, Exam exam){
            var resources = resourceManager.GetResourcesForExam(exam.ExamID);
            var nonRoomResources = resources.Where(r => r is not ExaminationRoom).ToList();
            if (nonRoomResources.Count == 0){
                Console.WriteLine("Not assigned yet.");
                return;
            }

            foreach (var resource in nonRoomResources){
                Console.WriteLine($"  - {resource.Name} | Category: {resource.Category} | " +
                        $"Type: {resource.Type} | Quantity: {resource.Quantity}");
            }
        }

        /// <summary>
        /// Allows the student to book a non room resource for one of their exams
        /// </summary>
        public void BookResourceForExam(ResourceManager resourceManager)
        {
            var exams = GetUpcomingStudentExams();
            if (NoExamsFound(exams)) return;

            DisplayStudentExams(exams);
            var selectedExam = SelectExam(exams);
            if (selectedExam == null) return;

            var availableResources = GetAvailableResources(resourceManager, selectedExam.ExamID);
            if (NoResourcesAvailable(availableResources)) return;

            DisplayAvailableResources(availableResources);
            var resourceToBook = SelectResource(availableResources);
            if (resourceToBook == null) return;

            var quantity = GetValidQuantity(resourceToBook);
            if (quantity <= 0) return;

            CompleteBooking(resourceManager, selectedExam, resourceToBook, quantity);
        //     //Get student's exams
        //     var exams = _examManager.GetStudentExams(student, DateTime.Now, DateTime.Now.AddDays(72));
        //     if (exams.Count == 0)
        //     {
        //         Console.WriteLine("You are not registered for any upcoming exams.");
        //         return;
        //     }

        //     //Show registered exams
        //     Console.WriteLine("Your Upcoming Exams:");
        //     foreach (var ex in exams)
        //     {
        //         Console.WriteLine($"[{ex.ExamID}] {ex.EventTitle} - {ex.Date:yyyy-MM-dd}");
        //     }

        //     //Ask which exam to book resources for
        //     Console.Write("Enter the Exam ID to book a resource for: ");
        //     if (!int.TryParse(Console.ReadLine(), out int chosenExamId))
        //     {
        //         Console.WriteLine("Invalid input.");
        //         return;
        //     }

        //     var selectedExam = exams.FirstOrDefault(e => e.ExamID == chosenExamId);
        //     if (selectedExam == null)
        //     {
        //         Console.WriteLine("You are not registered for that exam.");
        //         return;
        //     }

        //     //Show available resources excluding exam rooms
        //     var availableResources = resourceManager.GetResourcesForExam(chosenExamId)
        //         .Where(r => r.GetType() != typeof(ExaminationRoom) && r.IsAvailable && r.Quantity > 0)
        //         .ToList();

        //     if (availableResources.Count == 0)
        //     {
        //         Console.WriteLine("No bookable resources available.");
        //         return;
        //     }

        //     Console.WriteLine("\nAvailable Resources:");
        //     foreach (var r in availableResources)
        //     {
        //         Console.WriteLine($"[{r.ResourceID}] {r.Name} | Category: {r.Category} | Qty: {r.Quantity}");
        //     }

        //     //Prompt for resource ID
        //     Console.Write("Enter the Resource name to book: ");
        //     string? resourceName = Console.ReadLine()?.Trim();

        //     var resourceToBook = availableResources
        //         .FirstOrDefault(r => string.Equals(r.Name, resourceName, StringComparison.OrdinalIgnoreCase));

        //     if (resourceToBook == null)
        //     {
        //         Console.WriteLine("No matching resource found or unavailable.");
        //         return;
        //     }

        //     // Quantity input and validation
        //     Console.Write("Enter quantity to book: ");
        //     if (!int.TryParse(Console.ReadLine(), out int qty) || qty <= 0 || qty > resourceToBook.Quantity)
        //     {
        //         Console.WriteLine("Invalid quantity or exceeds available amount.");
        //         return;
        //     }

        //     // Book the resource
        //     resourceToBook.Quantity -= qty;
        //     resourceToBook.IsAvailable = resourceToBook.Quantity > 0;

        //     selectedExam.ProvidedResources ??= new List<Resource>();

        //     resourceManager.UpdateResource(resourceToBook);
        //     _examManager.UpdateExam(selectedExam);

        //     // Save updates
        //     _examManager.UpdateExam(selectedExam);
        //     Console.WriteLine($"Resource '{resourceToBook.Name}' booked successfully for exam '{selectedExam.EventTitle}'.");
        // 
        }


        private void DisplayStudentExams(List<Exam> exams){
            Console.WriteLine("Your Upcoming Exams:");
            foreach (var exam in exams){
                Console.WriteLine($"[{exam.ExamID}] {exam.EventTitle} - {exam.Date:yyyy-MM-dd}");
            }
        }

        private Exam? SelectExam(List<Exam> exams){
            Console.Write("Enter the Exam ID to book a resource for: ");
            if (!int.TryParse(Console.ReadLine(), out int examId)){
                Console.WriteLine("Invalid input.");
                return null;
            }

            var selectedExam = exams.FirstOrDefault(e => e.ExamID == examId);
            if (selectedExam == null) Console.WriteLine("You are not registered for that exam.");
            return selectedExam;
        }

        private List<Resource> GetAvailableResources(ResourceManager resourceManager, int examId){
            return resourceManager.GetResourcesForExam(examId)
                .Where(r => r is not ExaminationRoom && r.IsAvailable && r.Quantity > 0)
                .ToList();
        }

        private bool NoResourcesAvailable(List<Resource> resources){
            if (resources.Count > 0) return false;
                Console.WriteLine("No bookable resources available.");
                return true;
        }

        private void DisplayAvailableResources(List<Resource> resources){
            Console.WriteLine("\nAvailable Resources:");
            foreach (var resource in resources){
                Console.WriteLine($"[{resource.ResourceID}] {resource.Name} | Category: {resource.Category} | Qty: {resource.Quantity}");
            }
        }

        private Resource? SelectResource(List<Resource> resources){
            Console.Write("Enter the Resource name to book: ");
            string? resourceName = Console.ReadLine()?.Trim();
            var selectedResource = resources.FirstOrDefault(r => 
            string.Equals(r.Name, resourceName, StringComparison.OrdinalIgnoreCase));
            if (selectedResource == null) Console.WriteLine("No matching resource found or unavailable.");
            return selectedResource;
        }

        private int GetValidQuantity(Resource resource){
            Console.Write("Enter quantity to book: ");
            if (!int.TryParse(Console.ReadLine(), out int qty) || qty <= 0 || qty > resource.Quantity){
                Console.WriteLine("Invalid quantity or exceeds available amount.");
                return -1;
            }
            return qty;
        }

        private void CompleteBooking(ResourceManager resourceManager, Exam exam, Resource resource, int quantity){
            resource.Quantity -= quantity;
            resource.IsAvailable = resource.Quantity > 0;

            exam.ProvidedResources ??= new List<Resource>();
            exam.ProvidedResources.Add(resource);

            resourceManager.UpdateResource(resource);
            _examManager.UpdateExam(exam);

            Console.WriteLine($"Resource '{resource.Name}' booked successfully for exam '{exam.EventTitle}'.");
        }

        // Override UserAction method to show teacher exam specifically
        public override void ViewUserExams()
        {
            var involvedExams = _examManager.GetTeacherExams(student.UserID, DateTime.Now, DateTime.Now.AddDays(32));

            if (involvedExams.Count == 0)
            {
                Console.WriteLine("You have no upcoming exams.");
            }
            else
            {
                foreach (var exam in involvedExams)
                {
                    Console.WriteLine(exam);
                    Console.WriteLine("------------------------------------");
                }
            }
        }


    }
}