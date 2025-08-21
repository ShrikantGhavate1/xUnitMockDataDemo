
namespace UnitTestMock
{
    public class LicenseEvaluator : ILicenseEvaluator
    {
        private readonly ILicenseService _licenseService;

        public LicenseEvaluator(ILicenseService licenseService)
        {
            _licenseService = licenseService;
        }

        public string LicenseRemark(string siteKey)
        {
            string userId = "Shrikant_123";
            string remark = _licenseService.GetLicenseKey(siteKey);
            return $"'{siteKey}' is being used by admin user: {userId}";
        }
    }
}
