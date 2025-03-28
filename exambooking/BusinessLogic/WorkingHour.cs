namespace ExamBooking.BusinessLogic{
    public class WorkingHour{
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }

        public WorkingHour(DateTime startDate, DateTime endDate){
            this.StartDate = startDate;
            this.EndDate = endDate;
        }
    }

}