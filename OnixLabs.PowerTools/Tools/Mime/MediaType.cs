namespace OnixLabs.PowerTools.Tools.Mime;

/// <summary>
/// Represents a media (MIME) type and the file extensions that use it.
/// </summary>
/// <param name="Extensions">The file extensions, with their dots, such as <c>.jpg .jpeg</c>.</param>
/// <param name="Type">The media type, such as <c>image/jpeg</c>.</param>
/// <param name="Description">What the files are, in plain words.</param>
/// <param name="Note">Something worth knowing, such as that the type isn't registered with IANA, or <see langword="null"/>.</param>
internal sealed record MediaType(string Extensions, string Type, string Description, string? Note = null);
