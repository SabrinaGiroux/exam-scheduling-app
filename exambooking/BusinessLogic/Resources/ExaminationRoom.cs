namespace ExamBooking.BusinessLogic {
    public class ExaminationRoom : Resource{

        public int MaximumConcurrentUses { get; set; } = 1;
        public List<Exam> CurrentBookings { get; } = new List<Exam>();
        public ExaminationRoom(int id, string name, string type, DateTime expiryDate): base(id, name,type,expiryDate){
            Type = "Reusable";
        }
    

        public override bool IsAvailable(DateTime startTime, DateTime endTime){
            if (ExpiryDate < DateTime.Now){
                return false;
            }
            int overlappingBookings = 0;
            foreach (var booking in CurrentBookings){
                if (booking.StartTime < endTime && booking.EndTime > startTime){
                    overlappingBookings++;
                    if (overlappingBookings >= MaximumConcurrentUses){
                        return false;
                    }
                }
            }
            return true;
        }
         public bool BookExam(Exam exam) {
            // Ensure the room is available
            if (IsAvailable(exam.StartTime, exam.EndTime)) {
                CurrentBookings.Add(exam);
                return true;
            } else {
                return false;
            }
        }

        // Method to remove a completed exam booking
        public void RemoveBooking(Exam exam) {
            if (CurrentBookings.Contains(exam)) {
                CurrentBookings.Remove(exam);
            }
        }
    }
}