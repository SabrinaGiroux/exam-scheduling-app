using ExamBooking.BusinessLogic.Users;
namespace ExamBooking.BusinessLogic
{
    /// author: SungeunKim
    /// 3/20/2025
    // <summary>
    /// This class represents a resource used in the exams ex) classroom, desk, etc.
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

        public DateTime ExpiryDate { get; set; }
        //public List<Exam> ReservedFor { get; } = new List<Exam>();
       
        /* !! COMMENTED OUT
        public Teacher Staff { get; set; }*/

        //Constructor to initialize a resource
        public Resource(string name, string type, int quantity, bool isAvailable, string category, int? capacity, DateTime expiryDate)
        {
            Name = name;
            Type = type;
            Quantity = quantity;
            IsAvailable = isAvailable;
            Category = category;
            Capacity = capacity;
            ExpiryDate = expiryDate;
        }

        public abstract bool IsAvailableDuring(DateTime startTime, DateTime endTime);
    }
}

// namespace ExamBooking.BusinessLogic
// {
//     /// author: SungeunKim
//     /// 3/20/2025
//     // <summary>
//     /// This class represents a resource used in the exams ex) classroom, desk, etc.
//     /// </summary>
//     public abstract class Resource
//     {
//         // Unique id for the resource
//         public int ResourceID { get; set; }

//         // Resource name
//         public string Name { get; set; }

//         //Type of the resource
//         public string Type { get; set; }

//         //Quantity of the resource
//         //public int Quantity { get; set; }

//         // Indicates if the resource is currently available
//         //public bool IsAvailable { get; set; }

//         // Category of the resource
//         //public string Category { get; set; }

//         // Capacity of the resourc, especially, for classroom, lab, gym
//         //public int? Capacity { get; set; }

//         public DateTime ExpiryDate { get; set; }
//         //public List<Exam> ReservedFor { get; } = new List<Exam>();
//         public Teacher Staff { get; set; }
//         //Constructor to initialize a resource
//         public Resource(int id, string name, string type, DateTime expiryDate)
//         {
//             ResourceID = id;
//             Name = name;
//             Type = type;
//             // Quantity = quantity;
//             // IsAvailable = isAvailable;
//             // Category = category;
//             // Capacity = capacity;
//             ExpiryDate = expiryDate;
//         }

//         public abstract bool IsAvailable(DateTime startTime, DateTime endTime);

//         // public void UpdateAvailability()
//         // {
//         //     IsAvailable = Quantity > 0;
//         // }

//         // public abstract bool CanReserve(Exam eventItem);

//         // public void Reserve(Exam eventItem){
//         //     if(CanReserve(eventItem)){
//         //         ReservedFor.Add(eventItem);
//         //     }

//         // }

//         // public void Release(Exam eventItem){
//         //     ReservedFor.Remove(eventItem);
//         // }

//         // public bool IsAvailableToSchedule(DateTime startTime, DateTime endTime){
//         //     foreach(var ex in ReservedFor){
//         //         if (ex.StartTime < endTime && ex.EndTime > startTime){
//         //             return false;
//         //         }
//         //     }
//         //     return true;
//         // }

//     }
// }
