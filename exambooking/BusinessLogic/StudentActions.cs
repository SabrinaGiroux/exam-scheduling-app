using ExamBooking.Data;

namespace ExamBooking.BusinessLogic
{
    /// Author: Sungeun Kim
    // <summary>
    /// This class manages actions specific to what Student users can do
    /// </summary>
    public class StudentActions
    {
        private readonly Student student;
        private readonly ExamManager _examManager;

        // initializes a StudentActions
        public StudentActions(Student s, ExamManager examManager)
        {
            //Validate student and examManager are not null
            student = s ?? throw new ArgumentNullException(nameof(s));
            _examManager = examManager ?? throw new ArgumentNullException(nameof(examManager));
        }

        // Registers the studnt for an exam
        public void RegisterForExam(int examId)
        {
            //Retrieve exam by id
            var exam = _examManager.ViewExam(examId);

            //Check if exam exists
            if (exam == null)
            {
                throw new ArgumentException("ERROR: Exam not found");
            }
            //Check if student is already registered
            bool isRegistered = false;
            if (exam.Attendees != null)
            {
                foreach (var user in exam.Attendees)
                {
                    if (user.UserID == _student.UserID)
                    {
                        isRegistered = true;
                        break;
                    }
                }
            }
            if (isRegistered)
            {
                return;
            }

            //Add exam to student's list and student to exam's attendees
            student.AddExam(exam);
            if (exam.Attendees == null)
            {
                exam.Attendees = new List<User>();
            }
            exam.Attendees.Add(_student);
        }

        // retrieves the student's registered exams
        public List<Exam> ViewRegisteredExams()
        {
            //Create and return a copy of the ParticipatingExams list
            return new List<Exam>(student.ParticipatingExams);
        }
    }
}