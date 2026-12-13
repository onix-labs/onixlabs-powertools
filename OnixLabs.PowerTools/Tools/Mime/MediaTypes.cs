namespace OnixLabs.PowerTools.Tools.Mime;

/// <summary>
/// Represents the media types of the files developers meet most, as web servers and browsers use them.
/// </summary>
internal static class MediaTypes
{
    /// <summary>
    /// The note for a type that isn't in the IANA registry, but is widely used.
    /// </summary>
    private const string Unregistered = "Not registered with IANA, but widely used.";

    /// <summary>
    /// Gets the media types, grouped by kind of file.
    /// </summary>
    /// <value>Text and code, images, audio, video, fonts, documents, archives, and others.</value>
    public static IReadOnlyList<MediaType> All { get; } =
    [
        new(".txt", "text/plain", "Plain text"),
        new(".html .htm", "text/html", "HTML web page"),
        new(".css", "text/css", "CSS stylesheet"),
        new(".js .mjs", "text/javascript", "JavaScript", "RFC 9239 made this the standard type; application/javascript is obsolete."),
        new(".json", "application/json", "JSON"),
        new(".jsonld", "application/ld+json", "JSON-LD linked data"),
        new(".map", "application/json", "Source map"),
        new(".webmanifest", "application/manifest+json", "Web app manifest"),
        new(".xml", "application/xml", "XML", "text/xml is also used."),
        new(".xhtml", "application/xhtml+xml", "XHTML web page"),
        new(".csv", "text/csv", "Comma-separated values"),
        new(".tsv", "text/tab-separated-values", "Tab-separated values"),
        new(".md .markdown", "text/markdown", "Markdown"),
        new(".yaml .yml", "application/yaml", "YAML", "Registered by RFC 9512 in 2024; text/yaml and application/x-yaml are older."),
        new(".ics", "text/calendar", "iCalendar event"),
        new(".vcf", "text/vcard", "vCard contact"),
        new(".atom", "application/atom+xml", "Atom feed"),
        new(".rss", "application/rss+xml", "RSS feed", Unregistered),
        new(".sql", "application/sql", "SQL script"),
        new(".sh", "application/x-sh", "Shell script", Unregistered),
        new(".wasm", "application/wasm", "WebAssembly module"),

        new(".png", "image/png", "PNG image"),
        new(".jpg .jpeg", "image/jpeg", "JPEG image"),
        new(".gif", "image/gif", "GIF image"),
        new(".webp", "image/webp", "WebP image"),
        new(".avif", "image/avif", "AVIF image"),
        new(".svg", "image/svg+xml", "SVG vector image"),
        new(".ico", "image/vnd.microsoft.icon", "Icon", "Browsers also accept image/x-icon."),
        new(".bmp", "image/bmp", "Bitmap image"),
        new(".tif .tiff", "image/tiff", "TIFF image"),
        new(".heic", "image/heic", "HEIC image"),

        new(".mp3", "audio/mpeg", "MP3 audio"),
        new(".wav", "audio/wav", "WAV audio", "IANA registers audio/vnd.wave; browsers use audio/wav."),
        new(".ogg .oga", "audio/ogg", "Ogg audio"),
        new(".flac", "audio/flac", "FLAC audio"),
        new(".aac", "audio/aac", "AAC audio"),
        new(".m4a", "audio/mp4", "MPEG-4 audio"),
        new(".mid .midi", "audio/midi", "MIDI", Unregistered),
        new(".weba", "audio/webm", "WebM audio"),

        new(".mp4", "video/mp4", "MPEG-4 video"),
        new(".webm", "video/webm", "WebM video"),
        new(".ogv", "video/ogg", "Ogg video"),
        new(".mov", "video/quicktime", "QuickTime video"),
        new(".avi", "video/x-msvideo", "AVI video", Unregistered),
        new(".mkv", "video/x-matroska", "Matroska video", "The long-standing unregistered type; IANA has since registered video/matroska."),
        new(".ts", "video/mp2t", "MPEG transport stream", "Beware: .ts is also TypeScript source."),
        new(".m3u8", "application/vnd.apple.mpegurl", "HLS playlist"),

        new(".woff2", "font/woff2", "WOFF 2 web font"),
        new(".woff", "font/woff", "WOFF web font"),
        new(".ttf", "font/ttf", "TrueType font"),
        new(".otf", "font/otf", "OpenType font"),
        new(".eot", "application/vnd.ms-fontobject", "Embedded OpenType font"),

        new(".pdf", "application/pdf", "PDF document"),
        new(".rtf", "application/rtf", "Rich Text Format document"),
        new(".doc", "application/msword", "Word document (legacy)"),
        new(".docx", "application/vnd.openxmlformats-officedocument.wordprocessingml.document", "Word document"),
        new(".xls", "application/vnd.ms-excel", "Excel workbook (legacy)"),
        new(".xlsx", "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Excel workbook"),
        new(".ppt", "application/vnd.ms-powerpoint", "PowerPoint presentation (legacy)"),
        new(".pptx", "application/vnd.openxmlformats-officedocument.presentationml.presentation", "PowerPoint presentation"),
        new(".odt", "application/vnd.oasis.opendocument.text", "OpenDocument text"),
        new(".ods", "application/vnd.oasis.opendocument.spreadsheet", "OpenDocument spreadsheet"),
        new(".odp", "application/vnd.oasis.opendocument.presentation", "OpenDocument presentation"),
        new(".epub", "application/epub+zip", "EPUB e-book"),

        new(".zip", "application/zip", "ZIP archive"),
        new(".gz", "application/gzip", "Gzip archive"),
        new(".tar", "application/x-tar", "Tar archive", Unregistered),
        new(".7z", "application/x-7z-compressed", "7-Zip archive", Unregistered),
        new(".rar", "application/vnd.rar", "RAR archive"),
        new(".bz2", "application/x-bzip2", "Bzip2 archive", Unregistered),
        new(".jar", "application/java-archive", "Java archive"),

        new(".bin", "application/octet-stream", "Arbitrary binary data", "The type to use when nothing more specific fits."),
        new(".exe .dll", "application/vnd.microsoft.portable-executable", "Windows executable"),
        new(".apk", "application/vnd.android.package-archive", "Android app package"),
        new(".pem", "application/x-pem-file", "PEM key or certificate", Unregistered),
        new(".cer .crt .der", "application/pkix-cert", "X.509 certificate", "application/x-x509-ca-cert is also common."),
        new(".p12 .pfx", "application/pkcs12", "PKCS #12 key store", "application/x-pkcs12 is also common."),
        new(".php", "application/x-httpd-php", "PHP script", Unregistered)
    ];
}
