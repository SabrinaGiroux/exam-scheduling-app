using ExamBooking.BusinessLogic.Users;
namespace ExamBooking.BusinessLogic
{
    /// author: SungeunKim
    /// 3/20/2025
    // <summary>
    // This is an abstract class meant to be extended by specific resource types.
    /// </summary> 
    public abstract class Resource
    {
        // Unique id for the resource
        public int ResourceID { get; set; }

        // Resource name
        public string Name { get; set; }

        //Type of the resource
        public string Type { get; set; }

        //Quantity of the resource
        public int Quantity { get; set; }

        // Indicates if the resource is currently available
        public bool IsAvailable { get; set; }

        // Category of the resource
        public string Category { get; set; }

        // Capacity of the resourc, especially, for classroom, lab, gym
        public int? Capacity { get; set; }

        // Expiration or deactivation date of the resource - utc
        public DateTime ExpiryDate { get; set; }

        public string ResourceType { get; set; } = "";


        // reverse navigation property from Resource to Exam: list of exams this resource is assigned to
        public List<Exam> AssignedExams { get; set; } = new();

        //Parameterless constructor for EF
        public Resource() { }


        //Constructor to initialize a resource
        public Resource(string name, string type, int quantity, bool isAvailable, string category, int? capacity, DateTime expiryDate)
        {
            Name = name;
            Type = type;
            Quantity = quantity;
            IsAvailable = isAvailable;
            Category = category;
            Capacity = capacity;
            ExpiryDate = expiryDate.ToUniversalTime();
        }

        /// Abstract method to determine if the resource is available during a specific time
        ///Subclasses must implement their own availability logic
        public abstract bool IsAvailableDuring(DateTime startTime, DateTime endTime);

        public override string ToString()
        {
            return $"{Name} ({Type}) - Qty: {Quantity} | Category: {Category} | Expiry date: {ExpiryDate}";
        }

    }
}
