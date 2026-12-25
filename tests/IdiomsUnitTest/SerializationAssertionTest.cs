using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.Serialization;
using AutoFixture.Idioms;
using Xunit;

namespace AutoFixture.IdiomsUnitTest;

public class SerializationAssertionTest
{
    [Fact]
    public void VerifyAcceptsEqualValuesAfterSerialization()
    {
        var sut = new SerializationAssertion(new Fixture(), RoundTripValue);

        sut.Verify(typeof(string), typeof(int));
    }

    [Fact]
    public void VerifyDetectsLostDataEvenWhenDeserializationSucceeds()
    {
        var fixture = new Fixture();
        fixture.Inject(new Sample { Text = "original" });
        var sut = new SerializationAssertion(fixture, RoundTripValue);

        var exception = Assert.Throws<SerializationAssertionException>(() => sut.Verify(typeof(Sample)));

        Assert.Contains(typeof(Sample).FullName, exception.Message);
    }

    [Fact]
    public void VerifyUsesSuppliedComparer()
    {
        var fixture = new Fixture();
        fixture.Inject("Hello");
        var sut = new SerializationAssertion(fixture, value => ((string)value).ToUpperInvariant(),
            StringComparer.OrdinalIgnoreCase);

        sut.Verify(typeof(string));
    }

    [Fact]
    public void VerifyRejectsNullResultForNonNullSpecimen()
    {
        var sut = new SerializationAssertion(new Fixture(), _ => null);

        Assert.Throws<SerializationAssertionException>(() => sut.Verify(typeof(string)));
    }

    [Fact]
    public void VerifyPreservesSerializerError()
    {
        var expected = new SerializationException();
        var sut = new SerializationAssertion(new Fixture(), _ => throw expected);

        var actual = Assert.Throws<SerializationException>(() => sut.Verify(typeof(string)));

        Assert.Same(expected, actual);
    }

    [Fact]
    public void ConstructorExposesDependencies()
    {
        var builder = new Fixture();
        Func<object, object> roundTrip = RoundTripValue;
        var comparer = StringComparer.Ordinal;
        var sut = new SerializationAssertion(builder, roundTrip, comparer);

        Assert.Same(builder, sut.Builder);
        Assert.Same(roundTrip, sut.RoundTrip);
        Assert.Same(comparer, sut.Comparer);
    }

    [Fact]
    public void ConstructorUsesDefaultComparer()
    {
        var sut = new SerializationAssertion(new Fixture(), RoundTripValue);

        Assert.Same(EqualityComparer<object>.Default, sut.Comparer);
    }

    [Fact]
    public void ConstructorRejectsNullBuilder()
    {
        Assert.Throws<ArgumentNullException>("builder", () => new SerializationAssertion(null, RoundTripValue));
    }

    [Fact]
    public void ConstructorRejectsNullRoundTrip()
    {
        Assert.Throws<ArgumentNullException>("roundTrip", () => new SerializationAssertion(new Fixture(), null));
    }

    [Fact]
    public void ConstructorRejectsNullComparer()
    {
        Assert.Throws<ArgumentNullException>("comparer",
            () => new SerializationAssertion(new Fixture(), RoundTripValue, null));
    }

    [Fact]
    public void VerifyRejectsNullType()
    {
        var sut = new SerializationAssertion(new Fixture(), RoundTripValue);

        Assert.Throws<ArgumentNullException>("type", () => sut.Verify((Type)null));
    }

    [Fact]
    public void ExceptionHasDefaultMessage()
    {
        Assert.NotEmpty(new SerializationAssertionException().Message);
    }

    [Fact]
    public void ExceptionPreservesMessageAndInnerException()
    {
        var inner = new SerializationException();
        var exception = new SerializationAssertionException("Mismatch", inner);

        Assert.Equal("Mismatch", exception.Message);
        Assert.Same(inner, exception.InnerException);
    }

    private static object RoundTripValue(object value)
    {
        var serializer = new DataContractSerializer(value.GetType());
        using var stream = new MemoryStream();
        serializer.WriteObject(stream, value);
        stream.Position = 0;
        return serializer.ReadObject(stream);
    }

    [DataContract]
    private class Sample
    {
        // Deliberately omit DataMember to simulate a serializer losing this property.
        public string Text { get; set; }

        public override bool Equals(object obj) => obj is Sample other && Text == other.Text;

        public override int GetHashCode() => Text?.GetHashCode() ?? 0;
    }
}
