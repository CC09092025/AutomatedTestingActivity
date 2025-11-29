using AutomatedTestingActivity.Services;
namespace AutomatedTestingActivity.Test
{
    [TestClass]
    public class ValidationServiceTests
    {
        private IValidationService _service;

        [TestInitialize]
        public void Setup()
        {
            _service = new ValidationService();
        }

        [TestMethod]
        public void IsPasswordStrong_ReturnsTrue_ForValidPassword()  // HAPPY PATH
        {
            // Arrange
            string password = "StrongPass1";

            // Act
            bool result = _service.IsPasswordStrong(password);

            // Assert
            Assert.IsTrue(result);
        }

        [TestMethod]
        public void IsPasswordStrong_ReturnsFalse_WhenTooShort()  // FAILURE
        {
            // Arrange
            string password = "Ab1";

            // Act
            bool result = _service.IsPasswordStrong(password);

            // Assert
            Assert.IsFalse(result);
        }

        [TestMethod]
        public void IsPasswordStrong_ReturnsFalse_WhenMissingNumber()  // FAILURE
        {
            // Arrange
            string password = "PasswordA";

            // Act
            bool result = _service.IsPasswordStrong(password);

            // Assert
            Assert.IsFalse(result);
        }

        [TestMethod]
        public void IsPasswordStrong_ReturnsFalse_WhenNullOrEmpty()  // EDGE CASE
        {
            // Arrange
            string password = "";

            // Act
            bool resultEmpty = _service.IsPasswordStrong(password);
            bool resultNull = _service.IsPasswordStrong(null);

            // Assert
            Assert.IsFalse(resultEmpty);
            Assert.IsFalse(resultNull);
        }
    }
}
