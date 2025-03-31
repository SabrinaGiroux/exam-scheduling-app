namespace ExamBooking.BusinessLogic
{
    ///Author: Sungeun Kim 
    // <summary>
    /// This class manages actions specific to what Teacher users can do
    /// </summary>
    public class TeacherActions
    {
        private readonly Teacher _teacher;
        private readonly ExamManager _examManager;
        private readonly ResourceManager _resourceManager;

        //Initializes new TeacherActions
        public TeacherActions(Teacher teacher, ExamManager examManager, ResourceManager resourceManager)
        {
            //Validate techer, examManager, and resourceManager are not null
            _teacher = teacher ?? throw new ArgumentNullException(nameof(teacher));
            _examManager = examManager ?? throw new ArgumentNullException(nameof(examManager));
            _resourceManager = resourceManager ?? throw new ArgumentNullException(nameof(resourceManager));

        }

        // Creates a new exam with specifed resources and quantities
        public void CreateExam(Exam exam, List<string> resourceIds, List<int> quantities)
        {
            //validate resource ids & quantities match in count
            if (resourceIds == null || quantities == null || resourceIds.Count != quantities.Count)
                throw new ArgumentException("Resource ids & quantities must match in count and should not be null");

            // Check resource availability and book them and throwing exception if unavailable
            // if (!_resourceManager.BookMultipleResources(resourceIds, quantities))
            //     throw new InvalidOperationException("Required resources unavailable");


            exam.Attendees ??= new List<User>();

            // Add teacher to attendees and exam to teacher's list
            exam.Attendees.Add(_teacher);
            _teacher.AddExam(exam);

            //  add exam to ExamManager
            // Note: temporarily commented out to build
            // _examManager.AddExam(exam);
        }
    }
}