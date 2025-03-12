namespace ExamBooking.BusinessLogic
{
    /// author: SungeunKim
    // <summary>
    /// This class represents a resource used in the exam system. ex) classroom, desk, etc.
    /// </summary>
    public class Resource
    {
        // Unique identifier for the resource
        public string ResourceID { get; set; }

        // Resource name. ex) Room 4D.1, desk1
        public string Name { get; set; }

        // Indicates if the resource is currently available
        public bool IsAvailable { get; private set; }

        //Constructor to initialize a resource
        public Resource(string resourceID, string name, bool isAvailable = true)
        {
            ResourceID = resourceID;
            Name = name;
            IsAvailable = isAvailable;
        }

        ///Marks the resource as unavailable, meaning the resource is already booked
        public void UnavailableReource()
        {
            // !!TODO: Implement logic to mark the resource as booked!!
            IsAvailable = false;
        }

        /// <summary>
        /// Marks the resource as available
        /// </summary>
        public void AvailableResource()
        {
            // T!ODO:Implement logic to mark the resource as available!
            IsAvailable = true;
        }
    }
}
