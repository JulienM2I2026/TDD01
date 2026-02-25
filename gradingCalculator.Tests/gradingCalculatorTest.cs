namespace gradingCalculator.Tests;

[TestClass]
public class gradingCalculatorTest
{
    [TestMethod]
    public void WhenGetGrade_95_90_Then_A()
    {
        var gradingCalculator = new GradingCalculator(95, 90);
        var result = gradingCalculator.GetGrade();
        Assert.AreEqual('A', result);
    }

    [TestMethod]
    public void WhenGetGrade_85_90_Then_B()
    {
        var gradingCalculator = new GradingCalculator(85, 90);
        var result = gradingCalculator.GetGrade();
        Assert.AreEqual('B', result);
    }
    [TestMethod]
    public void WhenGetGrade_65_90_Then_C()
    {
        var gradingCalculator = new GradingCalculator(65, 90);
        var result = gradingCalculator.GetGrade();
        Assert.AreEqual('C', result);
    }
    [TestMethod]
    public void WhenGetGrade_95_65_Then_B()
    {
        var gradingCalculator = new GradingCalculator(95, 65);
        var result = gradingCalculator.GetGrade();
        Assert.AreEqual('B', result);
    }
    [TestMethod]
    public void WhenGetGrade_95_55_Then_F()
    {
        var gradingCalculator = new GradingCalculator(95, 55);
        var result = gradingCalculator.GetGrade();
        Assert.AreEqual('F', result);
    }
    [TestMethod]
    public void WhenGetGrade_65_55_Then_F()
    {
        var gradingCalculator = new GradingCalculator(65, 55);
        var result = gradingCalculator.GetGrade();
        Assert.AreEqual('F', result);
    }
    [TestMethod]
    public void WhenGetGrade_50_90_Then_F()
    {
        var gradingCalculator = new GradingCalculator(50, 90);
        var result = gradingCalculator.GetGrade();
        Assert.AreEqual('F', result);
    }
}
