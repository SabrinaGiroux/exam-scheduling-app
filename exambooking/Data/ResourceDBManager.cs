namespace ExamBooking.DataAccess
{
    /// <summary>
    /// Manages database operations related to resource storage and allocation
    /// </summary>
    public class ResourceDatabaseManager
    {
        // Retrieves all resources from DB
        public List<Resource> GetAllResources()
        {
            // T!!ODO: Implement DB query to fetch all resources!!
            return null;
        }

        // Marks a resource as booked in the DB
        public bool BookResource(string resourceID)
        {
            //!!TODO:mplement DB update logic for booking a resource!!
            return false;
        }

        //Marks a resource as available in the DB
        public bool ReleaseResource(string resourceID)
        {
            //TODO:Implement DB update logic for releasing a resource!!
            return false;
        }
    }
}
