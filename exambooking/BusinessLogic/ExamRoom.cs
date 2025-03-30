namespace ExamBooking.BusinessLogic{
    public class ExamRoom{
        
        public int RoomId { get; }
        public string Building { get; set; }
        public int Capacity { get; set; }
        public List<Exam> ScheduledExams { get; set; } = new List<Exam>();
        
        public ExamRoom(int roomId, string building, int capacity){
            RoomId = roomId;
            Building = building;
            Capacity = capacity;
        }

        public bool IsAvailable(DateTime start, DateTime end){
            return !ScheduledExams.Any(e => e.Overlaps(start, end));
        }

        public void ReserveForExam(Exam exam){
            if(IsAvailable(exam.StartTime, exam.EndTime)){
                ScheduledExams.Add(exam);
            }
        }
    }
}