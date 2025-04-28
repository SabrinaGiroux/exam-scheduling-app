using ExamBooking.BusinessLogic.Users;
using ExamBooking.Data;
using Microsoft.EntityFrameworkCore;

namespace ExamBooking.BusinessLogic
{
    // Manages exam creation, editing, viewing, attendee management, and resource assignment.
    /// Interfaces with the ExamBookingContext to persist and retrieve exam data.
    public class ExamManager
    {
        private readonly ExamBookingContext _context;

        // Initializes with the specified db context
        public ExamManager(ExamBookingContext context)
        {
            _context = context;
        }

        // Creates a new exam and saves it to the db.
        public void CreateExam(Exam newExam)
        {
            _context.Exams.Add(newExam);
            _context.SaveChanges();
        }

        // Prompts the user for exam info through console input and returns the values
        public (int examId, string title, string desc, DateTime start, DateTime end)? PromptExamInfo()
        {
            Console.Write("Enter exam ID: ");
            if (!int.TryParse(Console.ReadLine(), out int eid))
            {
                Console.WriteLine("Invalid exam ID.");
                return null;
            }

            Console.Write("Enter title: ");
            string? title = Console.ReadLine();
            Console.Write("Enter description: ");
            string? desc = Console.ReadLine();

            // Console.Write("Enter date (yyyy-MM-dd): ");
            // if (!DateTime.TryParse(Console.ReadLine(), out DateTime date))
            // {
            //     Console.WriteLine("The entered date was incorrectly formatted.");
            //     return null;
            // }

            // Console.Write("Enter start time (HH:mm): ");
            // if (!TimeSpan.TryParse(Console.ReadLine(), out TimeSpan startTime))
            // {
            //     Console.WriteLine("The entered start time was incorrectly formatted.");
            //     return null;
            // }

            // Console.Write("Enter end time (HH:mm): ");
            // if (!TimeSpan.TryParse(Console.ReadLine(), out TimeSpan endTime))
            // {
            //     Console.WriteLine("The entered end time was incorrectly formatted.");
            //     return null;
            // }
            if (!TryParseExamDateTime(out DateTime start, out DateTime end)){
                return null;
            }
            return (eid, title!, desc!, start, end);
        }

        private bool TryParseExamDateTime(out DateTime start, out DateTime end){
            Console.Write("Enter date (yyyy-MM-dd): ");
            if (!DateTime.TryParse(Console.ReadLine(), out DateTime date)){
                Console.WriteLine("The entered date was incorrectly formatted.");
                start = end = DateTime.MinValue;
                return false;
            }
            Console.Write("Enter start time (HH:mm): ");
            if (!TimeSpan.TryParse(Console.ReadLine(), out TimeSpan startTime)){
                Console.WriteLine("The entered start time was incorrectly formatted.");
                start = end = DateTime.MinValue;
                return false;
            }

            Console.Write("Enter end time (HH:mm): ");
            if (!TimeSpan.TryParse(Console.ReadLine(), out TimeSpan endTime)){
                Console.WriteLine("The entered end time was incorrectly formatted.");
                start = end = DateTime.MinValue;
                return false;
            }
            start = date + startTime;
            end = date + endTime;
            return true;
        }

        // Updates all properties of an existing exam with values from the given updated object
        public void EditExam(int examId, Exam updatedExam)
        {
            var exam = _context.Exams.Include(e => e.Attendees).FirstOrDefault(e => e.ExamID == examId);
            if (exam != null)
            {
                exam.EventTitle = updatedExam.EventTitle;
                exam.EventDescription = updatedExam.EventDescription;
                exam.Date = updatedExam.Date;
                exam.StartTime = updatedExam.StartTime;
                exam.EndTime = updatedExam.EndTime;
                _context.SaveChanges();
            }
        }

        // Updates an existing exam in db
        public void UpdateExam(Exam exam)
        {
            _context.Exams.Update(exam);
            _context.SaveChanges();
        }

        // Returns a specific exam by ID, including attendees
        public Exam? ViewExam(int examId)
        {
            var exam = _context.Exams
                .Include(e => e.Attendees)
                .FirstOrDefault(e => e.ExamID == examId);
            return exam;
        }

        // Returns a string summary of all exams, or a message if no exams exist.
        public string ViewAllExams()
        {
            var exams = _context.Exams.Include(e => e.Attendees).ToList();
            if (exams.Count == 0)
                return "There are no exams.";

            return string.Join("\n\n", exams.Select(e => e.ToString()));
        }

        // Returns exams assigned to a specific teacher within a date range    
        public List<Exam> GetTeacherExams(int teacherId, DateTime start, DateTime end)
        {
            var teacherExams = _context.Exams
                .Where(e => e.TeacherId == teacherId && e.StartTime >= start.ToUniversalTime()
                        && e.EndTime <= end.ToUniversalTime())
                .ToList();
            return teacherExams;
        }

        // Returns exams a student is registered for within a date rang
        public List<Exam> GetStudentExams(User user, DateTime start, DateTime end)
        {
            var studentExams = _context.Exams
                .Include(e => e.Attendees)
                .Where(e => e.Attendees.Any(u => u.UserID == user.UserID)
                        && e.StartTime >= start.ToUniversalTime()
                        && e.EndTime <= end.ToUniversalTime())

                .ToList();
            return studentExams;
        }

        // Adds a student to the specified exam, if not already added
        public void AddAttendee(int examId, Student student)
        {
            var exam = _context.Exams.Include(e => e.Attendees).FirstOrDefault(e => e.ExamID == examId);
            if (exam != null && !exam.Attendees.Any(u => u.UserID == student.UserID))
            {
                exam.Attendees.Add(student);
                _context.SaveChanges();
            }
        }

        // Removes a student from the exam attendee list.
        public void RemoveAttendee(int examId, Student user)
        {
            var exam = _context.Exams.Include(e => e.Attendees).FirstOrDefault(e => e.ExamID == examId);
            if (exam != null && exam.Attendees.Any(u => u.UserID == user.UserID))
            {
                exam.Attendees.Remove(user);
                _context.SaveChanges();
            }
        }

        // Returns the list of students attending the specified exam.
        public List<Student> ViewAttendees(int examId)
        {
            var exam = _context.Exams.Include(e => e.Attendees).FirstOrDefault(e => e.ExamID == examId);
            return exam?.Attendees.ToList() ?? new List<Student>();
        }

        // Adds a resource to an exam if it is not already associated.
        public void AddResourceToExam(int examId, Resource resource)
        {
            var exam = _context.Exams
                .Include(e => e.ProvidedResources)
                .FirstOrDefault(e => e.ExamID == examId);

            if (exam != null)
            {
                if (!exam.ProvidedResources.Any(r => r.ResourceID == resource.ResourceID))
                {
                    exam.ProvidedResources.Add(resource);
                    _context.SaveChanges();
                }
            }
        }

        public List<Exam> GetAllExams()
        {
            return _context.Exams
                .Include(e => e.Attendees)
                .Include(e => e.Room)
                .ToList();
        }

    }
}

