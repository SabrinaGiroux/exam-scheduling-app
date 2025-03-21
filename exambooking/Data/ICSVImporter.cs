using System.Collections.Generic;
using ExamBooking.BusinessLogic;
using ExamBooking.Data;

namespace ExamBooking.Data
{
    /// author: SungeunKim
    /// 3/20/2025
    /// <summary> 
    /// Defines generic behaviors for reading and writing csv files
    /// <T> : Generic type parameter representing a data entity
    /// </summary>
    public interface ICSVImporter<T>
    {
        //Reads all entries from a csv file and returns them as a list
        List<T> ReadFromCSV();

        // Writes a list of entries to a csv file
        void WriteToCSV(List<T> records);
    }
}