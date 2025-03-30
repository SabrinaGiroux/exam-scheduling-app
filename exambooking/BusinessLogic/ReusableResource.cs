namespace ExamBooking.BusinessLogic {
    public class ReusableResource : Resource{

        public int MaximumUse { get; set; } = 1;
        public ReusableResource(string id, string name, string type, int quantity, bool isAvailable, string category, int capacity): base(id, name, type, quantity
        ,isAvailable, category, capacity){
            this.MaximumUse = 0;
        }

        public override bool CanReserve(Exam examItem){
            if(!IsAvailableToSchedule(examItem.StartTime, examItem.EndTime)){
                return false;
            }
            int overlappingEventCount = 0;
            foreach(var exam in ReservedFor){
                bool isOverlapping = exam.StartTime < exam.EndTime && exam.EndTime > exam.StartTime;
                if(isOverlapping){
                    overlappingEventCount++;
                }
            }
            bool canAddEvent = overlappingEventCount < MaximumUse;
            return canAddEvent;
        }
        }
        

    }
}