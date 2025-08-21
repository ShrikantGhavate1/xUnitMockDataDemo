Author: Shrikant  Ghavate
Date Created: August 22, 2025  
Technology Stack: .NET Core, Moq, xUnit

Overview:
---------
This solution demonstrates how to use the Moq NuGet package to mock dependencies in unit tests for a .NET Core console application. The focus is on testing the `LicenseEvaluator` class without relying on the actual implementation of `ILicenseService`.

Solution Structure:
-------------------
1. LicenseDemoApp – Main console application containing business logic.
2. LicenseDemoMockApp.Test – Test project using xUnit and Moq to validate functionality.

Key Components:
---------------
- ILicenseService: Interface representing a license service.
- DummyLicenseService: Dummy implementation of actual business logic of the service/third party API call.
- ILicenseEvaluator: Interface representing license evaluator (contract for business logic)
- LicenseEvaluator: Class that evaluates license keys and returns remarks.
- Program : Startup point where the Remark (method to be tested) method of the object of LicenseEvaluator class is called.

- LicenseEvaluatorTest: Unit test class using Moq to simulate `ILicenseService`.

Dependencies:
Go to the nuget package manager and install Moq package of version (4.20.72)
Make sure you have xUnit version (2.5.3)