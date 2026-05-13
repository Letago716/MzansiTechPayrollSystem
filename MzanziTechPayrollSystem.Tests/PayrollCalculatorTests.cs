using Microsoft.VisualStudio.TestTools.UnitTesting;
using MzansiTechPayrollSystem;

namespace MzansiTechPayrollSystem.Tests
{
    [TestClass]
    public sealed class PayrollCalculatorTests
    {
            private PayrollCalculator calculator;

            public TestContext TestContext { get; set; }

            [TestInitialize]
            public void Setup()
            {
                calculator = new PayrollCalculator();
            }

            [TestMethod]
            [TestCategory("Unit Test")]
            public void CalculateGrossPay_WhenHoursWorkedIs10_ShouldReturn9500()
            {
                double result = calculator.CalculateGrossPay(10);

                TestContext.WriteLine("Test Gross Pay Calculation.");
                TestContext.WriteLine("Expected: 9500");
                TestContext.WriteLine("Actual " + result);

                Assert.AreEqual(9500, result);
            }

            [TestMethod]
            [TestCategory("Unit Test")]
            public void CalculateUIF_WhenGrossPayIs9500_ShouldReturn95()
            {
                double result = calculator.CalculateUIF(9500);

                TestContext.WriteLine("Test UIF Calculation.");
                TestContext.WriteLine("Expected: 95");
                TestContext.WriteLine("Actual: " + result);

                Assert.AreEqual(95, result);
            }

            [TestMethod]
            [TestCategory("Unit Test")]
            public void CalculateMembershipFee_WhenGrossPayIs9500_ShouldReturn1235()
            {
                double result = calculator.CalculateMembershipFee(9500);
                TestContext.WriteLine("Test Membership Fee Calculation.");
                TestContext.WriteLine("Expected: 1235");
                TestContext.WriteLine("Actual: " + result);

                Assert.AreEqual(1235, result);
            }

            [TestMethod]
            [TestCategory("Unit Test")]
            public void CalculateNetPAYE_WhenGrossPayIs9500AndDependentsIs2_ShouldReturn2101Points88()
            {
                double result = calculator.CalculatePAYE(9500, 2);

                TestContext.WriteLine("Test Net PAYE Calculation.");
                TestContext.WriteLine("Expected: 2101.88");
                TestContext.WriteLine("Actual: " + result);

                Assert.AreEqual(2101.88, result, 0.01);
            }

            [TestMethod]
            [TestCategory("Unit Test")]
            public void CalculateTotalDeductions_WhenAllDeductionsGiven_ShouldReturn3431Points88()
            {
                double result = calculator.CalculateTotalDeductions(95, 2101.88, 1235);

                TestContext.WriteLine("Testing Total Deductions calculation");
                TestContext.WriteLine("Expected: 3431.88");
                TestContext.WriteLine("Actual: " + result);

                Assert.AreEqual(3431.88, result, 0.01);
            }

            [TestMethod]
            [TestCategory("Unit Test")]
            public void CalculateNetPay_WhenGrossPayAndDeductionsGiven_ShouldReturn6068Points12()
            {
                double result = calculator.CalculateNetPay(9500, 3431.88);
                TestContext.WriteLine("Testing Net Pay Calculation.");
                TestContext.WriteLine("Expected: 6068.12");
                TestContext.WriteLine("Actual: " + result);
                Assert.AreEqual(6068.12, result, 0.01);
            }
        
    }
}
