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

        public List<Exam> GetTeacherExams(int teacherId, DateTime start, DateTime end){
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

        public void AddAttendee(int examId, Student student)
        {
            var exam = _context.Exams.Include(e => e.Attendees).FirstOrDefault(e => e.ExamID == examId);
            if (exam != null && !exam.Attendees.Any(u => u.UserID == student.UserID))
            {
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
    }
}

