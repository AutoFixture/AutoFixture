using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using AutoFixture.Kernel;

namespace AutoFixture.Idioms;

/// <summary>
/// Verifies that a specimen remains equal to its original value after serialization and deserialization.
/// </summary>
/// <remarks>
/// Supply the serialization round trip used by the application. For types that use reference equality,
/// supply a comparer that checks the values that should survive the round trip.
/// </remarks>
public class SerializationAssertion : IdiomaticAssertion
{
    /// <summary>
    /// Initializes an assertion that compares the original and deserialized values using object equality.
    /// </summary>
    /// <param name="builder">Creates the original specimen.</param>
    /// <param name="roundTrip">Serializes a specimen and returns the deserialized value.</param>
    public SerializationAssertion(ISpecimenBuilder builder, Func<object, object> roundTrip)
        : this(builder, roundTrip, EqualityComparer<object>.Default)
    {
    }

    /// <summary>
    /// Initializes an assertion that compares the original and deserialized values using a custom comparer.
    /// </summary>
    /// <param name="builder">Creates the original specimen.</param>
    /// <param name="roundTrip">Serializes a specimen and returns the deserialized value.</param>
    /// <param name="comparer">Determines whether the deserialized value equals the original.</param>
    public SerializationAssertion(ISpecimenBuilder builder, Func<object, object> roundTrip, IEqualityComparer comparer)
    {
        Builder = builder ?? throw new ArgumentNullException(nameof(builder));
        RoundTrip = roundTrip ?? throw new ArgumentNullException(nameof(roundTrip));
        Comparer = comparer ?? throw new ArgumentNullException(nameof(comparer));
    }

    /// <summary>Gets the builder used to create specimens.</summary>
    public ISpecimenBuilder Builder { get; }

    /// <summary>Gets the function that serializes and deserializes each specimen.</summary>
    public Func<object, object> RoundTrip { get; }

    /// <summary>Gets the comparer used to check the deserialized value.</summary>
    public IEqualityComparer Comparer { get; }

    /// <summary>
    /// Creates a specimen of the supplied type and verifies that it survives a serialization round trip.
    /// Exceptions from the supplied round trip propagate to the caller.
    /// </summary>
    /// <param name="type">The type to verify.</param>
    /// <exception cref="SerializationAssertionException">The deserialized value differs from the original.</exception>
    public override void Verify(Type type)
    {
        if (type == null) throw new ArgumentNullException(nameof(type));

        var original = Builder.CreateAnonymous(type);
        var deserialized = RoundTrip(original);
        if (!Comparer.Equals(original, deserialized))
        {
            throw new SerializationAssertionException(string.Format(CultureInfo.CurrentCulture,
                "The deserialized specimen of type '{0}' does not equal the original specimen.", type.FullName));
        }
    }
}
