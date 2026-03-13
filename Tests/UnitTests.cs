using System;
using System.Collections.Generic;
using System.Text;

namespace Session_11.Tests
{
    using Xunit;

public class CalculatorTests
{
    [Fact]
    public void Add_Test1()
    {
        Calculator c = new Calculator();
        int result = c.Add(2,3);

        Assert.Equal(5, result);
    }

    [Fact]
    public void Add_Test2()
    {
        Calculator c = new Calculator();
        int result = c.Add(-2,3);

        Assert.Equal(1, result);
    }

    [Fact]
    public void Divide_Test1()
    {
        Calculator c = new Calculator();
        double result = c.Divide(10,2);

        Assert.Equal(5, result);
    }

    [Fact]
    public void Divide_Test2()
    {
        Calculator c = new Calculator();
        Assert.Throws<System.DivideByZeroException>(() => c.Divide(10,0));
    }
}

}
