using System.ComponentModel.DataAnnotations.Schema;
using ExamBooking.BusinessLogic.Users;
namespace ExamBooking.BusinessLogic
{
    /// <summary>
    /// Represents a reusable examination room resource
    /// Manages concurrent exam bookings and availability based on overlap and capacity
    /// </summary>
    public class ExaminationRoom : Resource
    {

        /// Maximum number of exams that can be held in this room
        /// Default is 1 
        public int MaximumConcurrentUses { get; set; } = 1;

        // EF is trying to map CurrentBookings as a relationship, but it doesn't know how because 
        //CurrentBookings is a plain List<Exam>, not marked with [NotMapped].
        // EF don't know how this relates to the database, and EF is assuming it's part of the model, so
        // add the [NotMapped] attribute to not to save this to the database
        [NotMapped]
        public List<Exam> CurrentBookings { get; set; } = new List<Exam>();

        // Constructor to initialize the examination room resource
        public ExaminationRoom(string name, string type, int quantity, bool isAvailable, string category, int? capacity, DateTime expiryDate)
            : base(name, "Reusable", quantity, isAvailable, category, capacity, expiryDate)
        {
            ResourceType = "ExaminationRoom";

            // !!! COMMENTED OUT !! need to figure out how to map teacher object to fit with Resource. 
            // for some reason it throws an error currently
            // Staff = new Teacher();
        }


        /// <summary>
        /// Checks if the room is available during the given time
        ///returns false if:
        /// 1.The resource is expired
        /// 2.The number of overlapping bookings reaches or exceeds the allowed maximum
        /// </summary>
        public override bool IsAvailableDuring(DateTime startTime, DateTime endTime)
        {
            if (ExpiryDate < DateTime.Now)
            {
                return false;
            }
            int overlappingBookings = 0;
            foreach (var booking in CurrentBookings)
            {
                if (booking.StartTime < endTime && booking.EndTime > startTime)
                {
                    overlappingBookings++;
                    if (overlappingBookings >= MaximumConcurrentUses)
                    {
                        return false;
                    }
                }
            }
            return true;
        }
    }
}