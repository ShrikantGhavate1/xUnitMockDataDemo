using UnitTestMock;

ILicenseService licenseService = new DummyLicenseService();
ILicenseEvaluator evaluator = new LicenseEvaluator(licenseService);

string siteKey = "211esaa7!465qwecwe";
string output = evaluator.LicenseRemark(siteKey);

Console.WriteLine(output);