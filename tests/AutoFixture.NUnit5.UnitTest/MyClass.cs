namespace AutoFixture.NUnit5.UnitTest;

public class MyClass
{
    public T Echo<T>(T item)
    {
        return item;
    }
}