namespace UnitTestMock
{
    public class DummyLicenseService : ILicenseService
    {
        public string GetLicenseKey(string siteKey)
        {
            return siteKey; // Just echoing back for demo purposes
        }
    }
}