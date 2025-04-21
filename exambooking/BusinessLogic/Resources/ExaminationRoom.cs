using System.ComponentModel.DataAnnotations.Schema;
using ExamBooking.BusinessLogic.Users;
namespace ExamBooking.BusinessLogic
{
    public class ExaminationRoom : Resource
    {

        public int MaximumConcurrentUses { get; set; } = 1;

        // EF is trying to map CurrentBookings as a relationship, but it doesn't know how because 
        //CurrentBookings is a plain List<Exam>, not marked with [NotMapped].
        // EF don't know how this relates to the database, and EF is assuming it's part of the model, so
        // add the [NotMapped] attribute to not to save this to the database
        [NotMapped]
        public List<Exam> CurrentBookings { get; set; } = new List<Exam>();

        public ExaminationRoom(string name, string type, int quantity, bool isAvailable, string category, int? capacity, DateTime expiryDate)
            : base(name, "Reusable", quantity, isAvailable, category, capacity, expiryDate)
        {
            // !!! COMMENTED OUT !! need to figure out how to map teacher object to fit with Resource. 
            // for some reason it throws an error currently
            // Staff = new Teacher();
        }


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
        public bool BookExam(Exam exam)
        {
            if (IsAvailableDuring(exam.StartTime, exam.EndTime))
            {
                CurrentBookings.Add(exam);
                return true;
            }
            return false;
        }

        // Method to remove a completed exam booking
        public void RemoveBooking(Exam exam)
        {
            if (CurrentBookings.Contains(exam))
            {
                CurrentBookings.Remove(exam);
            }
        }
    }
}