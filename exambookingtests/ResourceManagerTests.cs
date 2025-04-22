// using System.Collections.Generic;
// using ExamBooking.BusinessLogic;

// namespace ExamBooking.Tests
// {
//     /// Author: Sungeun Kim
//     ///3/20/2025
//     // <summary>
//     /// Unit tests for the ResourceManager class, including success and failure scenarios
//     /// </summary>
//     [TestClass]
//     public class ResourceManagerTests
//     {
//         private ResourceManager manager;

//         [TestInitialize]
//         public void Setup()
//         {
//             var list = new List<Resource>
//             {
//                 new Resource("1", "Paper", "Consumable", 1000, true, "general", 0),
//                 new Resource("2", "2F.18", "Reusable", 1, true, "lab", 30)
//             };
//             manager = new ResourceManager(list);
//         }

//         [TestMethod]
//         public void GetResourceById_ReturnCorrectResource()
//         {
//             var resource = manager.GetResourceById("1");
//             Assert.IsNotNull(resource);
//             Assert.AreEqual("Paper", resource.Name);
//         }

//         [TestMethod]
//         public void IsAvailable_ReturnTrue_WhenAvailable()
//         {
//             bool result = manager.IsAvailable("1");
//             Assert.IsTrue(result);
//         }

//         [TestMethod]
//         public void IsAvailable_ReturnFalse_WhenNotFound()
//         {
//             bool result = manager.IsAvailable("456");
//             Assert.IsFalse(result);
//         }

//         [TestMethod]
//         public void Book_success_WhenEnoughQuantity()
//         {
//             bool result = manager.Book("1", 50);
//             Assert.IsTrue(result);
//             Assert.AreEqual(950, manager.GetAvailableQuantity("1"));
//         }

//         [TestMethod]
//         public void Book_Fail_WhenInsufficientQuantity()
//         {
//             bool result = manager.Book("1", 2000);
//             Assert.IsFalse(result);
//         }

//         [TestMethod]
//         public void Book_Fail_WhenResourceNotFound()
//         {
//             bool result = manager.Book("ink", 10);
//             Assert.IsFalse(result);
//         }

//         [TestMethod]
//         public void Book_Fail_WhenQuantityIsZeroOrNegative()
//         {
//             Assert.IsFalse(manager.Book("1", 0));
//             Assert.IsFalse(manager.Book("1", -10));
//         }

//         [TestMethod]
//         public void Release_IncreaseQuantity()
//         {
//             manager.Book("1", 20);
//             manager.Release("1", 20);
//             Assert.AreEqual(1000, manager.GetAvailableQuantity("1"));
//         }

//         [TestMethod]
//         public void Release_Ignore_WhenInvalidQuantity()
//         {
//             int before = manager.GetAvailableQuantity("1");
//             manager.Release("1", -100);
//             Assert.AreEqual(before, manager.GetAvailableQuantity("1"));
//         }

//         [TestMethod]
//         public void BookMultiple_Success_WhenAllResourcesSufficient()
//         {
//             var ids = new List<string> { "1", "2" };
//             var quantities = new List<int> { 50, 1 };
//             bool result = manager.BookMultipleResources(ids, quantities);
//             Assert.IsTrue(result);
//         }

//         [TestMethod]
//         public void BookMultiple_Fail_WhenOneResourceInsufficient()
//         {
//             var ids = new List<string> { "1", "2" };
//             var quantities = new List<int> { 50, 5 };
//             bool result = manager.BookMultipleResources(ids, quantities);
//             Assert.IsFalse(result);
//         }

//         [TestMethod]
//         public void BookMultiple_Fail_WhenListCountsMismatch()
//         {
//             var ids = new List<string> { "1" };
//             var qtys = new List<int> { 10, 30 };
//             Assert.IsFalse(manager.BookMultipleResources(ids, qtys));
//         }

//         [TestMethod]
//         public void GetResourceById_ReturnNull_WhenIdIsNullOrInvalid()
//         {
//             Assert.IsNull(manager.GetResourceById(null));
//             Assert.IsNull(manager.GetResourceById("ink"));
//         }
//     }
// }