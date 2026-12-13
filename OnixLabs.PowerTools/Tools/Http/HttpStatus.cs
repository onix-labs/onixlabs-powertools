namespace OnixLabs.PowerTools.Tools.Http;

/// <summary>
/// Represents an HTTP status code, as the IANA HTTP Status Code Registry records it.
/// </summary>
/// <param name="Code">The three-digit code, such as 404.</param>
/// <param name="Name">The code's reason phrase, such as <c>Not Found</c>.</param>
/// <param name="Meaning">What a response with the code tells the client, in plain words.</param>
/// <param name="Specification">The document that defines the code, such as <c>RFC 9110</c>.</param>
internal sealed record HttpStatus(int Code, string Name, string Meaning, string Specification)
{
    /// <summary>
    /// Gets the class of the code, from its first digit.
    /// </summary>
    /// <value>The class, such as <c>4xx Client error</c>.</value>
    public string Class => (this.Code / 100) switch
    {
        1 => "1xx Informational",
        2 => "2xx Success",
        3 => "3xx Redirection",
        4 => "4xx Client error",
        _ => "5xx Server error"
    };
}
