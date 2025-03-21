using ExamBooking.BusinessLogic;
using ExamBooking.Data;

namespace ExamBooking.MockApp
{
    // Mock application to test the Resource feature
    public class MockApp
    {
        static void Main()
        {
            // Initialize resources
            List<Resource> resources = new List<Resource>
            {
                new Resource("1", "Paper", "Consumable", 1000, true, "General", 0),
                new Resource("2", "Desk", "Reusable", 10, true, "Furniture", 1),
                new Resource("3", "3D.1", "Reusable", 1, true, "classroom", 35)
            };

            ResourceManager resourceManager = new ResourceManager(resources);

            Console.WriteLine("Available Resources:");
            foreach (var resource in resourceManager.GetAllResources())
            {
                Console.WriteLine("ID: " + resource.ResourceID + ", Name: " + resource.Name + ", Quantity: " + resource.Quantity + ", Available: " + resource.IsAvailable);
            }

            // Try booking a resource
            Console.WriteLine("Try to book 2 Desks");
            bool success = resourceManager.Book("2", 2);
            Console.WriteLine(success ? "Booking successful!" : "Booking failed!");

            // Check updated resource list
            Console.WriteLine("\nUpdated Resources:");
            foreach (var resource in resourceManager.GetAllResources())
            {
                Console.WriteLine("ID: " + resource.ResourceID + ", Name: " + resource.Name + ", Quantity: " + resource.Quantity + ", Available: " + resource.IsAvailable);
            }

            // Release a resource
            Console.WriteLine("\nReleasing 1 Desk");
            resourceManager.Release("2", 1);

            Console.WriteLine("\nFinal Resource List:");
            foreach (var resource in resourceManager.GetAllResources())
            {
                Console.WriteLine("ID: " + resource.ResourceID + ", Name: " + resource.Name + ", Quantity: " + resource.Quantity + ", Available: " + resource.IsAvailable);
            }
        }
    }
}
