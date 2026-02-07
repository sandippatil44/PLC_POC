namespace Dws.Core.Interfaces;

/// <summary>
/// Interface for publishing messages to NATS JetStream
/// </summary>
public interface INatsPublisher
{
    /// <summary>
    /// Publishes a message to the specified subject
    /// </summary>
    /// <typeparam name="T">Type of message to publish</typeparam>
    /// <param name="subject">NATS subject to publish to</param>
    /// <param name="message">Message object to publish</param>
    Task PublishAsync<T>(string subject, T message);
}
