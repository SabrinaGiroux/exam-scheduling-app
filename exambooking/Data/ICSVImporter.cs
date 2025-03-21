using System.Collections.Generic;

namespace ExamBooking.BusinessLogic
{
    /// author: SungeunKim
    /// 3/20/2025
    /// <summary>
    /// Defines generic behaviors for reading and writing CSV files
    /// <T> : Generic type parameter representing a data entity
    /// </summary>
    public interface ICSVHandler<T>
    {
        //Reads all entries from a CSV file and returns them as a list
        List<T> ReadFromCSV();

        // Writes a list of entries to a CSV file
        void WriteToCSV(List<T> records);
    }
}