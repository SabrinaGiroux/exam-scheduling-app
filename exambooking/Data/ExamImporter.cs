namespace ExamBooking.DataAccess
{
    /// Author: Sungeun Kim 
    // <summary>
    /// This class is for extracting exam schedule data from "Dawson College Final Exam Schedule" (pdf file) and stores it in DB
    /// </summary>
    public class ExamImporter
    {
        private readonly string pdfFilePath;

        public ExamImporter(string filePath)
        {
            // !TOdo: Store file path for pdfFilePath extraction!!
        }

        /// <summary>
        /// Reads the exam schedule from a pdfFile and extracts structured data
        /// </summary>
        public List<Exam> ExtractExams()
        {
            // !!TODO: Implement file reading logic!!
            return null;
        }
    }
}
