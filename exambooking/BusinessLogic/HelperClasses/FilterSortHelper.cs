using System;
using System.Collections.Generic;
using System.Linq;
using ExamBooking.BusinessLogic.Users;

namespace ExamBooking.BusinessLogic.Helpers
{
    /// <summary>
    /// This is a helper class that provides reusable filtering and sorting logic
    /// for exams and resources across both student&teacher functionalitiess
    public static class SortingFilteringHelper
    {
        //STUDENT & TEACHER--------------------//
        // Filter exams by title
        public static List<Exam> FilterExamsByTitle(List<Exam> exams, string keyword)
        {
            return exams.Where(e => e.EventTitle.Contains(keyword, StringComparison.OrdinalIgnoreCase)).ToList();
        }
        // Sort exams by date
        public static List<Exam> SortExamsByDate(List<Exam> exams, bool ascending = true)
        {
            return ascending ? exams.OrderBy(e => e.StartTime).ToList() : exams.OrderByDescending(e => e.StartTime).ToList();
        }
        // Sort exams by title
        public static List<Exam> SortExamsByTitle(List<Exam> exams)
        {
            return exams.OrderBy(e => e.EventTitle).ToList();
        }


        //RESOURCES--------------------//

        // Filter resources by type (Reusable OR Comsumable)
        public static List<Resource> FilterResourcesByType(List<Resource> resources, string type)
        {
            return resources.Where(r => r.Type.Equals(type, StringComparison.OrdinalIgnoreCase)).ToList();
        }
        // Filter resources by availability
        public static List<Resource> FilterResourcesByAvailability(List<Resource> resources, bool available)
        {
            if (resources == null)
                return new List<Resource>();

            return resources
                .Where(r => r != null && r.IsAvailable == available)
                .ToList();
        }
        // Filter resources by category
        public static List<Resource> FilterResourcesByCategory(List<Resource> resources, string category)
        {
            return resources.Where(r => r.Category.Equals(category, StringComparison.OrdinalIgnoreCase)).ToList();
        }
        // Sort resources by name
        public static List<Resource> SortResourcesByName(List<Resource> resources)
        {
            return resources.OrderBy(r => r.Name).ToList();
        }
        // Sort resources by quantity
        public static List<Resource> SortResourcesByQuantity(List<Resource> resources, bool ascending = true)
        {
            return ascending ? resources.OrderBy(r => r.Quantity).ToList() : resources.OrderByDescending(r => r.Quantity).ToList();
        }
        // Sort resources by expiry
        public static List<Resource> SortResourcesByExpiry(List<Resource> resources)
        {
            return resources.OrderBy(r => r.ExpiryDate).ToList();
        }
    }
}
