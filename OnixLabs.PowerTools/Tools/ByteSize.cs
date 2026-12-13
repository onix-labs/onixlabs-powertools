using System.Globalization;

namespace OnixLabs.PowerTools.Tools;

/// <summary>
/// Represents the writing of a number of bytes for people to read.
/// </summary>
internal static class ByteSize
{
    /// <summary>
    /// Writes a number of bytes in the largest unit that keeps it at one or more.
    /// </summary>
    /// <param name="bytes">The number of bytes.</param>
    /// <returns>Returns the size, such as <c>512 bytes</c> or <c>1.5 MB</c>.</returns>
    public static string Describe(long bytes)
    {
        string[] units = ["bytes", "KB", "MB", "GB"];
        double size = bytes;
        int unit = 0;

        while (size >= 1024 && unit < units.Length - 1)
        {
            size /= 1024;
            unit++;
        }

        return unit is 0 ? $"{bytes.ToString("N0", CultureInfo.InvariantCulture)} bytes" : $"{size.ToString("0.#", CultureInfo.InvariantCulture)} {units[unit]}";
    }
}
