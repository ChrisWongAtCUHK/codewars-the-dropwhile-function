namespace Solution.Tests;

public class SolutionTest
{
    private Func<int, bool> isEven = (value) => value % 2 == 0;

    [SetUp]
    public void Setup()
    {
    }

    [Test, Order(1)]
    public void BasicTest1()
    {
        var expected = new int[] { 1, 5, 4, 3 };
        var actual = Kata.DropWhile(new int[] { 2, 6, 4, 10, 1, 5, 4, 3 }, isEven);

        Assert.That(actual, Is.EqualTo(expected));
    }

    [Test, Order(2)]
    public void BasicTest2()
    {
        var expected = new int[] { 5, 3, 4, 6 };
        var actual = Kata.DropWhile(new int[] { 2, 100, 1000, 10000, 5, 3, 4, 6 }, isEven);

        Assert.That(actual, Is.EqualTo(expected));
    }

    [Test, Order(3)]
    public void BasicTest3()
    {
        var expected = new int[] { };
        var actual = Kata.DropWhile(new int[] { 2, 4, 10, 100, 64, 78, 92 }, isEven);

        Assert.That(actual, Is.EqualTo(expected));
    }
}
