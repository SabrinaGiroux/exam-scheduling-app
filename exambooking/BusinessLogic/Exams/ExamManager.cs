using ExamBooking.BusinessLogic.Users;
using ExamBooking.Data;
using Microsoft.EntityFrameworkCore;

namespace ExamBooking.BusinessLogic
{
    public class ExamManager
    {
        private readonly ExamBookingContext _context;

        private List<Exam> exams = new List<Exam>();
        public ExamManager(ExamBookingContext context)
        {
            _context = context;
        }

        public void CreateExam(Exam newExam)
        {
            _context.Exams.Add(newExam);
            _context.SaveChanges();
        }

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

            Console.Write("Enter date (yyyy-MM-dd): ");
            if (!DateTime.TryParse(Console.ReadLine(), out DateTime date))
            {
                Console.WriteLine("The entered date was incorrectly formatted.");
                return null;
            }

            Console.Write("Enter start time (HH:mm): ");
            if (!TimeSpan.TryParse(Console.ReadLine(), out TimeSpan startTime))
            {
                Console.WriteLine("The entered start time was incorrectly formatted.");
                return null;
            }

            Console.Write("Enter end time (HH:mm): ");
            if (!TimeSpan.TryParse(Console.ReadLine(), out TimeSpan endTime))
            {
                Console.WriteLine("The entered end time was incorrectly formatted.");
                return null;
            }

            DateTime start = date + startTime;
            DateTime end = date + endTime;

            return (eid, title!, desc!, start, end);
        }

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

        // Updates an existing exam
        public void UpdateExam(Exam exam)
        {
            _context.Exams.Update(exam);
            _context.SaveChanges();
        }

        public Exam? ViewExam(int examId)
        {
            var exam = _context.Exams
                .Include(e => e.Attendees)
                .FirstOrDefault(e => e.ExamID == examId);
            return exam;
        }

        public string ViewAllExams()
        {
            var exams = _context.Exams.Include(e => e.Attendees).ToList();
            if (exams.Count == 0)
                return "There are no exams.";

            return string.Join("\n\n", exams.Select(e => e.ToString()));
        }

        public List<Exam> GetTeacherExams(int teacherId, DateTime start, DateTime end)
        {
            var teacherExams = _context.Exams
                .Where(e => e.TeacherId == teacherId && e.StartTime >= start.ToUniversalTime()
                        && e.EndTime <= end.ToUniversalTime())
                .ToList();
            return teacherExams;
        }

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

        // public void AddAttendee(int examId, Student student)
        // {
        //     var exam = _context.Exams.Include(e => e.Attendees).FirstOrDefault(e => e.ExamID == examId);
        //     if (exam != null && !exam.Attendees.Any(u => u.UserID == student.UserID))
        //     {
        //         exam.Attendees.Add(student);
        //         _context.SaveChanges();
        //     }
        // }
        public void AddAttendee(int examId, Student student){
            var exam = _context.Exams.Find(examId); // Uses EF's Find method instead of LINQ

            if (exam == null){
                throw new ArgumentException("Exam not found");
            }

            if (exam.Attendees == null){
                exam.Attendees = new List<Student>();
            }

            if (!exam.Attendees.Any(s => s.UserID == student.UserID)){
                exam.Attendees.Add(student);
                _context.SaveChanges();
            }
        }   


        public void RemoveAttendee(int examId, Student user)
        {
            var exam = _context.Exams.Include(e => e.Attendees).FirstOrDefault(e => e.ExamID == examId);
            if (exam != null && exam.Attendees.Any(u => u.UserID == user.UserID))
            {
                exam.Attendees.Remove(user);
                _context.SaveChanges();
            }
        }

        public List<Student> ViewAttendees(int examId)
        {
            var exam = _context.Exams.Include(e => e.Attendees).FirstOrDefault(e => e.ExamID == examId);
            return exam?.Attendees.ToList() ?? new List<Student>();
        }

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
    }
}

