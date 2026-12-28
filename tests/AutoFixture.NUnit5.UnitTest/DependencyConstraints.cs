using System.Linq;
using System.Reflection;
using NUnit.Framework;
using NUnit.Framework.Legacy;

namespace AutoFixture.NUnit5.UnitTest;

public class DependencyConstraints
{
    [Test]
    [InlineAutoData("FakeItEasy")]
    [InlineAutoData("Foq")]
    [InlineAutoData("FsCheck")]
    [InlineAutoData("Moq")]
    [InlineAutoData("NSubstitute")]
    [InlineAutoData("Rhino.Mocks")]
    [InlineAutoData("Unquote")]
    [InlineAutoData("xunit")]
    [InlineAutoData("xunit.extensions")]
    public void AutoFixtureNUnit5DoesNotReference(string assemblyName)
    {
        // Arrange
        // Act
        var references = typeof(AutoDataAttribute).GetTypeInfo().Assembly.GetReferencedAssemblies();
        // Assert
        ClassicAssert.False(references.Any(an => an.Name == assemblyName));
    }

    [Test]
    [InlineAutoData("FakeItEasy")]
    [InlineAutoData("Foq")]
    [InlineAutoData("FsCheck")]
    [InlineAutoData("Moq")]
    [InlineAutoData("NSubstitute")]
    [InlineAutoData("Rhino.Mocks")]
    [InlineAutoData("Unquote")]
    [InlineAutoData("xunit")]
    [InlineAutoData("xunit.extensions")]
    public void AutoFixtureNUnit5UnitTestsDoNotReference(string assemblyName)
    {
        // Arrange
        // Act
        var references = GetType().GetTypeInfo().Assembly.GetReferencedAssemblies();
        // Assert
        ClassicAssert.False(references.Any(an => an.Name == assemblyName));
    }
}