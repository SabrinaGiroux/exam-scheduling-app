using System.Resources;
using ExamBooking.BusinessLogic.Users;
using ExamBooking.Data;
using Microsoft.EntityFrameworkCore;

namespace ExamBooking.BusinessLogic
{

    public class ResourceManager
    {
        private readonly ExamBookingContext _context;

        public ResourceManager(ExamBookingContext context)
        {
            _context = context;
        }

        //Add a resource (consumable or reusable)
        public void AddResource(Resource resource, Teacher staff)
        {
            if (staff == null)
                throw new ArgumentException("Only staff can add resources");

            _context.Resources.Add(resource);
            _context.SaveChanges();
        }

        public async Task<Resource> AddResourceAsync(Resource resource, int teacherId){
            var teacher = await _context.Teachers.FindAsync(teacherId);
            if (teacher == null)
                throw new InvalidOperationException("Only teachers can add resources");

            await _context.Resources.AddAsync(resource);
            await _context.SaveChangesAsync();
            return resource;
        }
        public List<Resource> GetResourcesByType(string type)
        {
            var resources = _context.Resources
                .Where(r => r.Type == type)
                .ToList();
            return resources;
        }
        public async Task<List<Resource>> GetResourcesByTypeAsync(string type)
        {
            return await _context.Resources
                .Where(r => r.Type == type)
                .ToListAsync();
        }

        public Resource? GetResourceById(int resourceId)
        {
            var resource = _context.Resources.Find(resourceId);
            return resource;
        }
         public async Task<Resource?> GetResourceByIdAsync(int resourceId)
        {
            return await _context.Resources.FindAsync(resourceId);
        }

        public async Task<List<ExaminationRoom>> GetAvailableRoomsAsync(DateTime startTime, DateTime endTime)
        {
            var rooms = await _context.Resources
                .OfType<ExaminationRoom>()
                .ToListAsync();

            return rooms.Where(r => r.IsAvailableDuring(startTime, endTime)).ToList();
        }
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

        // View all resources
        public List<Resource> GetAllResources()
        {
            return _context.Resources.ToList();
        }

        // Update a resource
        public void UpdateResource(Resource resource)
        {
            _context.Resources.Update(resource);
            _context.SaveChanges();
        }

        // Remove a resource
        public bool RemoveResource(int resourceId)
        {
            var resource = _context.Resources.Find(resourceId);
            if (resource == null) return false;

            _context.Resources.Remove(resource);
            _context.SaveChanges();
            return true;
        }


        public Resource? PromptSelectAvailableExamRoom(Teacher staff)
        {
            Console.WriteLine("You need to add a room for this specific exam you want to create.");

            Console.Write("Enter new room name: ");
            string? name = Console.ReadLine();

            Console.Write("Enter category (for example: Classroom, Lab, Gym): ");
            string? category = Console.ReadLine();

            Console.Write("Enter capacity: ");
            int capacity = int.TryParse(Console.ReadLine(), out int rc) ? rc : 0;

            Console.Write("Enter expiry date (yyyy-MM-dd): ");
            DateTime expiry;
            if (!DateTime.TryParse(Console.ReadLine(), out expiry))
            {
                Console.WriteLine("Invalid input. Using 1 year from today.");
                expiry = DateTime.UtcNow.AddYears(1);
            }

            var newRoom = new ExaminationRoom(
                name,
                "Reusable",
                1,
                true,
                category,
                capacity,
                expiry
            );

            AddResource(newRoom, staff);
            Console.WriteLine($"Room '{name}' added as a new exam room.");

            return newRoom;
        }
    }
    // ///Author; SungeunKim 
    // /// 3/20/2025
    // // <summary>
    // /// Manages resources such as rooms, desk, and exam materials
    // /// </summary>
    // public class ResourceManager
    // {
    //     // List of all available resources
    //     private List<Resource> resources;

    //     // Constructor to initialize the resource manager
    //     public ResourceManager()
    //     {
    //         resources = new List<Resource>();
    //     }

    //     // Returns a resource by id and returns resource object
    //     public Resource GetResourceById(string id)
    //     {
    //         foreach (var resource in resources)
    //         {
    //             if (resource.ResourceID == id)
    //             {
    //                 return resource;
    //             }
    //         }
    //         return null;
    //     }

    //     public bool AddResource(User user, Resource resource){
    //         if(user is Teacher){
    //             resources.Add(resource);
    //             return true;
    //         }
    //         return false;
    //     }

    //     // Returns all resources
    //     public List<Resource> GetAllResources() => new List<Resource>(resources);

    //     // Checks if the resource is available
    //     //True if available, otherwise false
    //     public bool IsAvailable(string id)
    //     {
    //         var resource = GetResourceById(id);
    //         return resource != null && resource.IsAvailable && resource.Quantity > 0;
    //     }

    //     // Checks if a resource has enough quantity to be booked
    //     public bool HasSufficientQuantity(string id, int requiredQuantity)
    //     {
    //         var resource = GetResourceById(id);
    //         return resource != null && resource.Quantity >= requiredQuantity;
    //     }

    //     // Books a resource if sufficient quantity is available
    //     public bool Book(string id, int quantity)
    //     {
    //         if (quantity <= 0)
    //         {

    //             return false;
    //         }

    //         var resource = GetResourceById(id);
    //         if (resource != null && resource.IsAvailable && resource.Quantity >= quantity)
    //         {
    //             resource.Quantity -= quantity;
    //             resource.UpdateAvailability();
    //             return true;
    //         }
    //         return false;
    //     }
    //     // Releases a specified quantity of a resource
    //     public void Release(string id, int quantity)
    //     {
    //         if (quantity <= 0)
    //         {
    //             return;
    //         }

    //         var resource = GetResourceById(id);
    //         if (resource != null)
    //         {
    //             resource.Quantity += quantity;
    //             resource.UpdateAvailability();
    //         }
    //     }

    //     //to book multiple resources at once
    //     public bool BookMultipleResources(List<string> resourceIds, List<int> quantities)
    //     {
    //         if (resourceIds.Count != quantities.Count)
    //             return false;

    //         for (int i = 0; i < resourceIds.Count; i++)
    //         {
    //             if (!HasSufficientQuantity(resourceIds[i], quantities[i]))
    //                 return false;
    //         }

    //         for (int i = 0; i < resourceIds.Count; i++)
    //         {
    //             Book(resourceIds[i], quantities[i]);
    //         }

    //         return true;
    //     }

    //     // Releases multiple resources at once
    //     public void ReleaseMultipleResources(List<string> resourceIds, List<int> quantities)
    //     {
    //         for (int i = 0; i < resourceIds.Count && i < quantities.Count; i++)
    //         {
    //             Release(resourceIds[i], quantities[i]);
    //         }
    //     }

    //     //Gets the current quantity available for a resource
    //     public int GetAvailableQuantity(string id)
    //     {
    //         var resource = GetResourceById(id);
    //         return (resource != null) ? resource.Quantity : 0;
    //     }
    //     //Returns a list of all unavailable resources
    //     public List<Resource> GetUnavailableResources()
    //     {
    //         List<Resource> unavailableList = new List<Resource>();
    //         for (int i = 0; i < resources.Count; i++)
    //         {
    //             Resource resource = resources[i];
    //             if (!resource.IsAvailable || resource.Quantity <= 0)
    //             {
    //                 unavailableList.Add(resource);
    //             }
    //         }
    //         return unavailableList;
    //     }

    // }
}
