using ExamBooking.BusinessLogic.Users;

namespace ExamBooking.BusinessLogic
{

    public class ResourceManager
    {
        private List<Resource> _resources = new List<Resource>();
        private List<Exam> exams = new List<Exam>();
        public void AddResource(Resource resource, Teacher staff)
        {
            if (staff is null)
            {
                throw new ArgumentException("Only staff can add resources");
            }

            // !! COMMENETED OUT
            // resource.Staff = staff;
            _resources.Add(resource);
        }

        public List<Resource> GetResourcesByType(string type)
        {
            return _resources.FindAll(r => r.Type == type);
        }

        public Resource? GetResourceById(int resourceId)
        {
            return _resources.Find(r => r.ResourceID == resourceId);
        }

        public List<Resource> GetAvailableRooms(DateTime startTime, DateTime endTime)
        {
            List<Resource> availableRooms = new List<Resource>();

            // Loop through all resources
            foreach (var resource in _resources)
            {
                // Check if the current resource is an ExaminationRoom
                if (resource is ExaminationRoom room && room.IsAvailableDuring(startTime, endTime))
                {
                    // Add it to the available rooms list
                    availableRooms.Add(room);
                }
            }

            // Return the list of available rooms
            return availableRooms;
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
