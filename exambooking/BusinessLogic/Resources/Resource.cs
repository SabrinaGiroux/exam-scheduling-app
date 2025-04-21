using System.ComponentModel.DataAnnotations;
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
        [Key]
        public int ResourceID { get; set; }

        // Resource name
        [Required]
        [StringLength(100)]
        public string Name { get; set; }

        //Type of the resource
        [Required]
        [StringLength(50)]
        public string Type { get; set; }

        //Quantity of the resource
        [Range(0, int.MaxValue)]
        public int Quantity { get; set; }

        // Indicates if the resource is currently available
        public bool IsAvailable { get; set; }

        // Category of the resource
        [StringLength(50)]
        public string Category { get; set; }

        // Capacity of the resourc, especially, for classroom, lab, gym
        [Range(1, int.MaxValue)]
        public int? Capacity { get; set; }

        public DateTime ExpiryDate { get; set; }

        // reverse navigation property from Resource to Exam
        public List<Exam> AssignedExams { get; set; } = new();


        //public List<Exam> ReservedFor { get; } = new List<Exam>();

        /* !! COMMENTED OUT
        public Teacher Staff { get; set; }*/

        //Parameterless constructor for EF Core
        public Resource() { }


        //Constructor to initialize a resource
        public Resource(string name, string type, int quantity, bool isAvailable, string category, int? capacity, DateTime expiryDate)
        {
            if(name.Equals(null)){
                throw new ArgumentException("Name cant be null");
            }
            if(type.Equals(null)){
                throw new ArgumentException("Type cant be null");
            }
            if(quantity< 0){
                throw new ArgumentException("Quantity cant be less than 0");
            }
            if(category.Equals(null)){
                throw new ArgumentException("Category cant be null");
            }
             if(capacity< 0){
                throw new ArgumentException("Capacity cant be less than 0");
            }
            Name = name;
            Type = type;
            Quantity = quantity;
            IsAvailable = isAvailable;
            Category = category;
            Capacity = capacity;
            ExpiryDate = expiryDate.ToUniversalTime();
        }

        public abstract bool IsAvailableDuring(DateTime startTime, DateTime endTime);
    }
}
