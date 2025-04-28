using System.Resources;
using ExamBooking.BusinessLogic.Users;
using ExamBooking.Data;
using Microsoft.EntityFrameworkCore;

namespace ExamBooking.BusinessLogic
{

    /// <summary>
    /// Manages resources for the exam system, including rooms and generic tools
    /// Handles creation, lookup, update, and deletion of resources using EF
    /// </summary>
    public class ResourceManager
    {
        private readonly ExamBookingContext _context;

        // Initializes the ResourceManager with db context.
        public ResourceManager(ExamBookingContext context)
        {
            _context = context;
        }

        //Add a resource (consumable or reusable) to db, Only teacher are allowed to add resource
        public void AddResource(Resource resource, Teacher staff)
        {
            if (staff == null)
                throw new ArgumentException("Only staff can add resources");

            _context.Resources.Add(resource);
            _context.SaveChanges();
        }

        // Returns all resources of a specific type    
        public List<Resource> GetResourcesByType(string type)
        {
            var resources = _context.Resources
                .Where(r => r.Type == type)
                .ToList();
            return resources;
        }

        // Returns a specific resource by its id
        public Resource? GetResourceById(int resourceId)
        {
            var resource = _context.Resources.Find(resourceId);
            return resource;
        }

        // Returns available exam rooms for a specified time
        /// This uses IsAvailableDuring() logic defined in ExaminationRoom.
        public List<Resource> GetAvailableRooms(DateTime startTime, DateTime endTime)
        {
            var available = _context.Resources
                .OfType<ExaminationRoom>()
                .AsEnumerable()
                .Where(room => room.IsAvailableDuring(startTime, endTime))
                .Cast<Resource>()
                .ToList();
            return available;
        }

        // Returns a List<Resource>, which will contain all the resources associated with the exam
        public List<Resource> GetResourcesForExam(int examId)
        {
            //Queries the Exams table from the EF database context
            var exam = _context.Exams
                .Include(e => e.ProvidedResources)

                //fetches the first matching Exam with that examId, or null if not found
                .FirstOrDefault(e => e.ExamID == examId);

            //If exam is not null: Return the list of ProvidedResources as List
            //If exam is null (no exam with that ID found): Return an empty list instead of throwing a null exception
            return exam?.ProvidedResources.ToList() ?? new List<Resource>();
        }

        // Return all resources currently in the system
        public List<Resource> GetAllResources()
        {
            return _context.Resources.ToList();
        }

        // Update a resource indb
        public void UpdateResource(Resource resource)
        {
            _context.Resources.Update(resource);
            _context.SaveChanges();
        }

        // Remove a resource from dv by id
        public bool RemoveResource(int resourceId)
        {
            var resource = _context.Resources.Find(resourceId);
            if (resource == null) return false;

            _context.Resources.Remove(resource);
            _context.SaveChanges();
            return true;
        }

        // Prompts a teacher to input a new room via console input and creates it.    
        // public Resource? PromptSelectAvailableExamRoom(Teacher staff)
        // {
        //     Console.WriteLine("You need to add a room for this specific exam you want to create.");
        //     Console.Write("Enter new room name: ");
        //     string? name = Console.ReadLine();
        //     Console.Write("Enter category (for example: Classroom, Lab, Gym): ");
        //     string? category = Console.ReadLine();
        //     Console.Write("Enter capacity: ");
        //     int capacity = int.TryParse(Console.ReadLine(), out int rc) ? rc : 0;
        //     Console.Write("Enter expiry date (yyyy-MM-dd): ");
        //     DateTime expiry;
        //     if (!DateTime.TryParse(Console.ReadLine(), out expiry)){
        //         Console.WriteLine("Invalid input. Using 1 year from today.");
        //         expiry = DateTime.UtcNow.AddYears(1);
        //     }
        //     var newRoom = new ExaminationRoom(
        //         name,
        //         "Reusable",
        //         1,
        //         true,
        //         category,
        //         capacity,
        //         expiry
        //     );

        //     AddResource(newRoom, staff);
        //     Console.WriteLine($"Room '{name}' added as a new exam room.");

        //     return newRoom;
        // }

        public Resource? PromptSelectAvailableExamRoom(Teacher staff){
            Console.WriteLine("You need to add a room for this specific exam you want to create.");
    
            var roomDetails = PromptRoomDetails();
            if (roomDetails == null) return null;

            var newRoom = CreateRoomResource(roomDetails.Value);
            AddResource(newRoom, staff);
    
            Console.WriteLine($"Room '{newRoom.Name}' added as a new exam room.");
            return newRoom;
        }

        private (string name, string category, int capacity, DateTime expiry)? PromptRoomDetails(){
            Console.Write("Enter new room name: ");
            string? name = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(name)) return null;

            Console.Write("Enter category (for example: Classroom, Lab, Gym): ");
            string? category = Console.ReadLine();
            if (string.IsNullOrWhiteSpace(category)) return null;

            Console.Write("Enter capacity: ");
            int capacity = int.TryParse(Console.ReadLine(), out int rc) ? rc : 0;

            Console.Write("Enter expiry date (yyyy-MM-dd): ");
            if (!DateTime.TryParse(Console.ReadLine(), out DateTime expiry)){
                Console.WriteLine("Invalid input. Using 1 year from today.");
                expiry = DateTime.UtcNow.AddYears(1);
            }

            return (name, category, capacity, expiry);
        }

        private ExaminationRoom CreateRoomResource((string name, string category, int capacity, DateTime expiry) details){
            return new ExaminationRoom(
                details.name,
                "Reusable",
                1,
                true,
                details.category,
                details.capacity,
                details.expiry
            );
        }

        public List<Resource> GetResourcesSortedByQuantity()
        {
            return _context.Resources
                .OrderByDescending(r => r.Quantity)
                .ToList();
        }

        public List<Resource> FilterResourcesByCategory(string category)
        {
            return _context.Resources
                .Where(r => r.Category.ToLower() == category.ToLower())
                .ToList();
        }
    }
}