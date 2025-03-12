
namespace ExamBooking.BusinessLogic
{
    ///Author; SungeunKim 
    // <summary>
    /// Manages resources such as classrooms, desk, and exam materials
    /// </summary>
    public class ResourceManager
    {
        // List of all available resources
        private List<Resource> resources;

        // Constructor to initialize the resource manager
        public ResourceManager()
        {
            // TODO:initialize resource list!!
        }

        /// <summary>
        /// Allocates a resource if available
        /// </summary>
        public bool AllocateResource(string resourceID)
        {
            // !!TODO: Implement logic to allocate a resource!!
            return false;
        }

        /// <summary>
        /// Releases a previously allocated resource.
        /// </summary>
        public void ReleaseResource(string resourceID)
        {
            //!!TODO: Implement logic to release a resource!!
        }

        //Checks if a specific resource is available
        public bool IsResourceAvailable(string resourceID)
        {
            //!TODO:implement logic to check resource availability
            return false;
        }
    }
}
