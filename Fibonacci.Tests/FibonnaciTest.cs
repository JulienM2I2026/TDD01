using Fibonnaci;
using System.Collections;

namespace Fibonacci.Tests;

[TestClass]
public class FibonnaciTest
{
    private Fibo fibo;

    private void SetUp(int range)
    {
        fibo = new Fibo(range);
    }

    [TestMethod]
    public void WhenFibo_Range_1_Then_NotNull()
    {
        SetUp(1);
        int length = fibo.GetFibSeries().Count();

        Assert.AreEqual(1, length);
    }

    [TestMethod]
    public void WhenFibo_Range_1_Then_Contains_0()
    {
        SetUp(1);
        CollectionAssert.Contains(fibo.GetFibSeries(), 0);
    }

    [TestMethod]
    public void WhenFibo_Range_6_Then_Contains_3()
    {
        SetUp(6);
        CollectionAssert.Contains(fibo.GetFibSeries(), 3);
    }

    [TestMethod]
    public void WhenFibo_Range_6_Then_Length_6()
    {
        SetUp(6);
        int length = fibo.GetFibSeries().Count();
        Assert.AreEqual(6, length);
    }

    [TestMethod]
    public void WhenFibo_Range_6_Then_Not_Contains_4()
    {
        SetUp(6);
        CollectionAssert.DoesNotContain(fibo.GetFibSeries(), 4);
    }

    [TestMethod]
    public void WhenFibo_Range_6_Then_Contains_Exactly_0_1_1_2_3_5()
    {
        SetUp(6);
        var expected = new List<int> { 0,1,1,2,3,5 };
        CollectionAssert.AreEquivalent(expected, fibo.GetFibSeries());
    }

    [TestMethod]
    public void WhenFibo_Range_6_Then_Elements_Ascendant()
    {
        SetUp(6);
        var series = fibo.GetFibSeries().ToList();

        for (int i = 1; i < series.Count; i++)
        {
            Assert.IsTrue(series[i] >= series[i - 1]);
        }
    }

    [TestMethod]
    [DataRow(1,0)]
    [DataRow(6, 3)]
    public void WhenFibo_Contains(int range, int contains)
    {
        SetUp(range);
        CollectionAssert.Contains(fibo.GetFibSeries(), contains);
    }

    [TestMethod]
    [DataRow(1, 1)]
    [DataRow(6, 6)]
    public void WhenFibo_Length(int range, int lengthExpected)
    {
        SetUp(range);
        int length = fibo.GetFibSeries().Count();
        Assert.AreEqual(lengthExpected, length);
    }

    [TestMethod]
    [DataRow(6, new int[] { 0, 1, 1, 2, 3, 5 })]
    [DataRow(6, new int[] { 0, 1, 1 })]
    [DataRow(6, new int[] { 0, 1, 1, 2, 3, 7 })]
    public void WhenFibo_SubSet(int range, int[] subset)
    {
        SetUp(range);
        CollectionAssert.IsSubsetOf(subset, fibo.GetFibSeries().ToList());
    }


}