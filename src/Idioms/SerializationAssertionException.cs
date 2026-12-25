using System;
using System.Runtime.Serialization;

namespace AutoFixture.Idioms;

/// <summary>
/// Indicates that a deserialized specimen differs from its original value.
/// </summary>
[Serializable]
public class SerializationAssertionException : Exception
{
    /// <summary>
    /// Initializes a new instance of the <see cref="SerializationAssertionException"/> class.
    /// </summary>
    public SerializationAssertionException()
        : base("The deserialized specimen does not equal the original specimen.")
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="SerializationAssertionException"/> class.
    /// </summary>
    /// <param name="message">
    /// The error message that explains the reason for the exception.
    /// </param>
    public SerializationAssertionException(string message)
        : base(message)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="SerializationAssertionException"/> class.
    /// </summary>
    /// <param name="message">
    /// The error message that explains the reason for the exception.
    /// </param>
    /// <param name="innerException">
    /// The exception that is the cause of the current exception.
    /// </param>
    public SerializationAssertionException(string message, Exception innerException)
        : base(message, innerException)
    {
    }

#if !NET8_0_OR_GREATER
    /// <summary>
    /// Initializes a new instance of the <see cref="SerializationAssertionException"/> class.
    /// </summary>
    /// <param name="info">
    /// The <see cref="System.Runtime.Serialization.SerializationInfo"/> that holds the
    /// serialized object data about the exception being thrown.
    /// </param>
    /// <param name="context">
    /// The <see cref="System.Runtime.Serialization.StreamingContext"/> that contains
    /// contextual information about the source or destination.
    /// </param>
    protected SerializationAssertionException(SerializationInfo info, StreamingContext context)
        : base(info, context)
    {
    }
#endif
}