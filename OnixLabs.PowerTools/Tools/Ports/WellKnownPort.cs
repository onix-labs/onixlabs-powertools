namespace OnixLabs.PowerTools.Tools.Ports;

/// <summary>
/// Represents a network port and the service that customarily uses it.
/// </summary>
/// <param name="Number">The port number.</param>
/// <param name="Transport">The transport the service uses: TCP, UDP, or both.</param>
/// <param name="Service">The service's name, such as <c>HTTPS</c>.</param>
/// <param name="Description">What the service is, in plain words.</param>
/// <param name="IsConvention">A value indicating whether the port is only a convention, rather than registered to the service with IANA.</param>
internal sealed record WellKnownPort(int Number, string Transport, string Service, string Description, bool IsConvention = false);
