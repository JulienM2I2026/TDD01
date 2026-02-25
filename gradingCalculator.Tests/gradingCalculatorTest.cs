namespace gradingCalculator.Tests;

[TestClass]
public class gradingCalculatorTest
{
    [TestMethod]
    public void WhenGetGrade_95_90_Then_A()
    {
        var gradingCalculator = new GradingCalculator();
        var result = gradingCalculator.GetGrade(95, 90);
        Assert.AreEqual('A', result);
    }

    [TestMethod]
    public void WhenGetGrade_85_90_Then_B()
    {
        var gradingCalculator = new GradingCalculator();
        var result = gradingCalculator.GetGrade(85, 90);
        Assert.AreEqual('B', result);
    }
    [TestMethod]
    public void WhenGetGrade_65_90_Then_C()
    {
        var gradingCalculator = new GradingCalculator();
        var result = gradingCalculator.GetGrade(65, 90);
        Assert.AreEqual('C', result);
    }
    [TestMethod]
    public void WhenGetGrade_95_65_Then_B()
    {
        var gradingCalculator = new GradingCalculator();
        var result = gradingCalculator.GetGrade(95, 65);
        Assert.AreEqual('B', result);
    }
    [TestMethod]
    public void WhenGetGrade_95_55_Then_F()
    {
        var gradingCalculator = new GradingCalculator();
        var result = gradingCalculator.GetGrade(95, 55);
        Assert.AreEqual('F', result);
    }
    [TestMethod]
    public void WhenGetGrade_65_55_Then_F()
    {
        var gradingCalculator = new GradingCalculator();
        var result = gradingCalculator.GetGrade(65, 55);
        Assert.AreEqual('F', result);
    }
    [TestMethod]
    public void WhenGetGrade_50_90_Then_F()
    {
        var gradingCalculator = new GradingCalculator();
        var result = gradingCalculator.GetGrade(50, 90);
        Assert.AreEqual('F', result);
    }
}
