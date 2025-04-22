// using ExamBooking.BusinessLogic;

// namespace ExamBooking.Tests
// {
//     /// Author: Sungeun Kim
//     /// 3/20/2025
//     // <summary>
//     /// Unit tests for the Resource class, testing correct constructor and invalid data
//     /// </summary>
//     [TestClass]
//     public class ResourceTests
//     {
//         [TestMethod]
//         public void Test_Constructor_InitializeAllFieldsCorrectly()
//         {
//             var resource = new Resource("1", "desk", "reusable", 1, true, "furniture", 0);

//             Assert.AreEqual("1", resource.ResourceID);
//             Assert.AreEqual("desk", resource.Name);
//             Assert.AreEqual("reusable", resource.Type);
//             Assert.AreEqual(1, resource.Quantity);
//             Assert.IsTrue(resource.IsAvailable);
//             Assert.AreEqual("furniture", resource.Category);
//             Assert.AreEqual(0, resource.Capacity);
//         }

//         [TestMethod]
//         public void Test_Constructor_HandleEmptyStrings_ZeroQuantity()
//         {
//             var resource = new Resource("", "", "", 0, false, "", 0);

//             Assert.AreEqual("", resource.ResourceID);
//             Assert.AreEqual("", resource.Name);
//             Assert.AreEqual("", resource.Type);
//             Assert.AreEqual(0, resource.Quantity);
//             Assert.IsFalse(resource.IsAvailable);
//             Assert.AreEqual("", resource.Category);
//             Assert.AreEqual(0, resource.Capacity);
//         }
//     }
// }