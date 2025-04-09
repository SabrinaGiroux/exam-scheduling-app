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
        private readonly UserManager _userManager;
        //private readonly ResourceManager _resourceManager;

        //Initializes new TeacherActions
        // add in constructor: ResourceManager resourceManager
        public TeacherActions(Teacher teacher, ExamManager examManager, UserManager userManager)
        {
            //Validate techer, examManager, and resourceManager are not null
            _teacher = teacher ?? throw new ArgumentNullException(nameof(teacher));
            _examManager = examManager ?? throw new ArgumentNullException(nameof(examManager));
            _userManager = userManager ?? throw new ArgumentNullException(nameof(userManager));
            //_resourceManager = resourceManager ?? throw new ArgumentNullException(nameof(resourceManager));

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

            // Check resource availability and book them and throwing exception if unavailable
            // if (!_resourceManager.BookMultipleResources(resourceIds, quantities))
            //     throw new InvalidOperationException("Required resources unavailable");

            // Initialize the exam's attendees list if it’s null
            exam.Attendees ??= new List<User>();

            //Add attendees to the exam based on provided user ids and update their exam lists
            //for foreach lop: loop through attendeeIds, retrieves each user, and then adds them to the exam
            foreach (var id in attendeeIds)
            {
                // Using GetUserByUsername with id as a string
                var user = _userManager.GetUserByUsername(id.ToString());
                if (user != null)
                {
                    //Add user to exam’s attendees
                    exam.Attendees.Add(user);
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
                _userManager.DeleteUser(user);
        }

        ///Adds a new resource to the system
        public void AddResourceInSystem(Resource resource)
        {
            //Validate the resource is not null
            if (resource == null)
                throw new ArgumentNullException(nameof(resource));

            // add resource using AddResource method in Teacher, this should be done only for Teacher
            //  Note: temporarily commented out to build 
            // _teacher.AddResource(resource);
        }
    }
}