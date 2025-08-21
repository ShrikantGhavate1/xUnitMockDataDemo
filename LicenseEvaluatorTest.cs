using Moq;

namespace UnitTestMock.Test
{
    public class LicenseEvaluatorTest
    {
        [Fact]
        public void LicenseRemark_ReturnsExpectedRemark()
            {
            // Using mock instead of real service using Moq nuget package
            var mockLicenseService = new Mock<ILicenseService>();
            mockLicenseService
                .Setup(service => service.GetLicenseKey("ABC123"))
                .Returns("TrialLicense");

            var evaluator = new LicenseEvaluator(mockLicenseService.Object);

            string result = evaluator.LicenseRemark("ABC123");
            string userId = "Shrikant_123";
            Assert.Equal($"'ABC123' is being used by admin user: {userId}", result);
            
        }
    }
}