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

        public async void CreateExam(Exam newExam)
        {
            if (await HasConflictsAsync(newExam)){
                throw new InvalidOperationException("Exam conflicts with existing schedule");

            }
            _context.Exams.Add(newExam);
            _context.SaveChanges();
        }

         public async Task<bool> HasConflictsAsync(Exam exam)
        {
            return await _context.Exams.AnyAsync(e =>
                (e.TeacherId == exam.TeacherId || e.RoomId == exam.RoomId) &&
                e.ExamID != exam.ExamID &&
                e.StartTime < exam.EndTime &&
                e.EndTime > exam.StartTime);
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
        public async void UpdateExam(Exam exam)
        {

            if (await HasConflictsAsync(exam)){
                throw new InvalidOperationException("Updated exam conflicts with existing schedule");
            }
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

        public async Task<Exam?> GetExamByIdAsync(int examId)
        {
            return await _context.Exams
                .Include(e => e.Teacher)
                .Include(e => e.Room)
                .Include(e => e.Attendees)
                .Include(e => e.ProvidedResources)
                .FirstOrDefaultAsync(e => e.ExamID == examId);
        }

        public async Task<IEnumerable<Exam>> GetAllExamsAsync()
        {
            return await _context.Exams
                .Include(e => e.Teacher)
                .Include(e => e.Room)
                .ToListAsync();
        }


        public List<Exam> GetTeacherExams(int teacherId, DateTime start, DateTime end)
        {
            var teacherExams = _context.Exams
                .Where(e => e.TeacherId == teacherId && e.StartTime >= start.ToUniversalTime()
                        && e.EndTime <= end.ToUniversalTime())
                .ToList();
            return teacherExams;
        }

        public async Task<IEnumerable<Exam>> GetExamsByStudentAsync(int studentId, DateTime? start = null, DateTime? end = null)
        {
            var query = _context.Exams
                .Include(e => e.Attendees)
                .Where(e => e.Attendees.Any(s => s.UserID == studentId));

            if (start.HasValue)
                query = query.Where(e => e.StartTime >= start.Value.ToUniversalTime());
            if (end.HasValue)
                query = query.Where(e => e.EndTime <= end.Value.ToUniversalTime());

            return await query.ToListAsync();
        }

         public async Task<IEnumerable<Exam>> GetExamsByTeacherAsync(int teacherId, DateTime? start = null, DateTime? end = null)
        {
            var query = _context.Exams
                .Where(e => e.TeacherId == teacherId);

            if (start.HasValue)
                query = query.Where(e => e.StartTime >= start.Value.ToUniversalTime());
            if (end.HasValue)
                query = query.Where(e => e.EndTime <= end.Value.ToUniversalTime());

            return await query.ToListAsync();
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

        public void AddAttendee(int examId, Student student)
        {
            var exam = _context.Exams.Include(e => e.Attendees).FirstOrDefault(e => e.ExamID == examId);
            if (exam != null && !exam.Attendees.Any(u => u.UserID == student.UserID))
            {
                exam.Attendees.Add(student);
                _context.SaveChanges();
            }
        }

         public async Task AddAttendeeAsync(int examId, int studentId)
        {
            var exam = await _context.Exams
                .Include(e => e.Attendees)
                .FirstOrDefaultAsync(e => e.ExamID == examId);

            var student = await _context.Students.FindAsync(studentId);

            if (exam == null || student == null)
                throw new KeyNotFoundException("Exam or student not found");

            if (!exam.Attendees.Any(s => s.UserID == studentId))
            {
                exam.Attendees.Add(student);
                await _context.SaveChangesAsync();
            }
        }

         public async Task RemoveAttendeeAsync(int examId, int studentId)
        {
            var exam = await _context.Exams
                .Include(e => e.Attendees)
                .FirstOrDefaultAsync(e => e.ExamID == examId);

            var student = exam?.Attendees.FirstOrDefault(s => s.UserID == studentId);

            if (student != null)
            {
                exam.Attendees.Remove(student);
                await _context.SaveChangesAsync();
            }
        }

        public async Task AddResourceToExamAsync(int examId, int resourceId)
        {
            var exam = await _context.Exams
                .Include(e => e.ProvidedResources)
                .FirstOrDefaultAsync(e => e.ExamID == examId);

            var resource = await _context.Resources.FindAsync(resourceId);

            if (exam == null || resource == null)
                throw new KeyNotFoundException("Exam or resource not found");

            if (!exam.ProvidedResources.Any(r => r.ResourceID == resourceId))
            {
                exam.ProvidedResources.Add(resource);
                await _context.SaveChangesAsync();
            }
        }

        public async Task RemoveResourceFromExamAsync(int examId, int resourceId)
        {
            var exam = await _context.Exams
                .Include(e => e.ProvidedResources)
                .FirstOrDefaultAsync(e => e.ExamID == examId);

            var resource = exam?.ProvidedResources.FirstOrDefault(r => r.ResourceID == resourceId);

            if (resource != null)
            {
                exam.ProvidedResources.Remove(resource);
                await _context.SaveChangesAsync();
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

