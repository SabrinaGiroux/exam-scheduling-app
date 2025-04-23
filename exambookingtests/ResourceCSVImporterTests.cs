// using ExamBooking.BusinessLogic;
// using ExamBooking.Data;
// using System.Collections.Generic;
// using System.IO;

// namespace ExamBooking.Tests
// {
//     ///Author: Sungeun Kim
//     ///3/20/2025
//     // <summary>
//     /// Unit tests for the ResourceCSVImporter class, ensuring it properly reads and writes to and from Resources.csv and handles errors
//     /// </summary>
//     [TestClass]
//     public class ResourceCSVImporterTests
//     {
//         private readonly string testFile = "example_resources.csv";

//         [TestCleanup]
//         public void Cleanup()
//         {
//             if (File.Exists(testFile))
//                 File.Delete(testFile);
//         }

//         [TestMethod]
//         public void WriteAndRead_ReturnCorrectData()
//         {
//             var handler = new ResourceCSVImporter(testFile);
//             var resources = new List<Resource>
//             {
//                 new Resource("1", "Paper", "Consumable", 1000, true, "general", 0),
//                 new Resource("2", "5D.12", "Reusable", 1, true, "classroom", 30)
//             };

//             handler.WriteToCSV(resources);
//             var result = handler.ReadFromCSV();

//             Assert.AreEqual(2, result.Count);
//             Assert.AreEqual("Paper", result[0].Name);
//             Assert.AreEqual("5D.12", result[1].Name);
//         }

//         [TestMethod]
//         public void Read_ReturnEmpty_WhenFileDoesNotExist()
//         {
//             var handler = new ResourceCSVImporter("anyfile.csv");
//             var result = handler.ReadFromCSV();

//             Assert.IsNotNull(result);
//             Assert.AreEqual(0, result.Count);
//         }

//         [TestMethod]
//         public void Read_SkipIncorrectRows()
//         {
//             File.WriteAllLines(testFile, new[]
//             {
//                 "id,name,type,quantity,availability,category,capacity",
//                 "1,Paper,Consumable,1000,true,general,",
//                 "incorrect,row"
//             });

//             var handler = new ResourceCSVImporter(testFile);
//             var result = handler.ReadFromCSV();

//             Assert.AreEqual(1, result.Count);
//             Assert.AreEqual("Paper", result[0].Name);
//         }

//         [TestMethod]
//         public void Read_ParseCapacity()
//         {
//             File.WriteAllLines(testFile, new[]
//             {
//                 "id,name,type,quantity,availability,category,capacity",
//                 "8,6A.1,Reusable,1,true,classroom,50"
//             });

//             var handler = new ResourceCSVImporter(testFile);
//             var result = handler.ReadFromCSV();

//             Assert.AreEqual(50, result[0].Capacity);
//         }

//         [TestMethod]
//         public void Read_DefaultCapacityToZero_IfEmpty()
//         {
//             File.WriteAllLines(testFile, new[]
//             {
//                 "id,name,type,quantity,availability,category,capacity",
//                 "9,1A.2,Reusable,1,true,classroom,"
//             });

//             var handler = new ResourceCSVImporter(testFile);
//             var result = handler.ReadFromCSV();

//             Assert.AreEqual(0, result[0].Capacity);
//         }
//     }
// }