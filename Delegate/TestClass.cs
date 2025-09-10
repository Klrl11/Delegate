using System;
using System.Collections.Generic;

class TestClass
{
    public string Name { get; set; }
    public int Value { get; set; }

    public TestClass(string name, int value)
    {
        Name = name;
        Value = value;
    }

    public override string ToString() => $"{Name}: {Value}";
}

class TestProgram
{
    static void TestGetMax()
    {
        var testData = new List<TestClass>
        {
            new TestClass("Первый", 10),
            new TestClass("Второй", 30),
            new TestClass("Третий", 20)
        };

        var maxItem = testData.GetMax(x => x.Value);
        Console.WriteLine($"Максимальный элемент: {maxItem}");
    }
}