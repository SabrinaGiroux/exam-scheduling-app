namespace ExamBooking.DataAccess
{
    /// Author: Sungeun Kim 
    // <summary>
    /// This class is for extracting exam schedule data from "Dawson College Final Exam Schedule" (pdf file) and stores it in DB
    /// </summary>
    public class ExamImporter
    {
        private readonly string pdfFilePath;
        private readonly ExamDatabaseManager dbManager;


        public ExamImporter(string filePath, ExamDatabaseManager dbManager)
        {
            // !TOdo: Store file path for pdfFilePath extraction!!
        }

        /// <summary>
        /// Reads the exam schedule from a pdfFile and extracts structured data and Stores extracted data in the database
        /// </summary>
        public void ImportExamsFromFile()
        {
            // !!TODO: Implement file reading and storing it to DB logic!!
        }

        /// <summary>
        /// Reads the exam schedule from a pdfFile and extracts structured data
        /// </summary>
        public List<Exam> ExtractExams()
        {
            // !!TODO: Implement file reading logic!!
            return null;
        }

        /// <summary>
        /// Parses extracted text and converts it into structured exam data
        /// </summary>
        private void ParseExamData(string text, List<Exam> exams)
        {
            // !!TODO:Implement parsing logic using regex or structured processing
            //such as course code, instructor, start time, end time, location, and etc.!!
        }
    }
}
