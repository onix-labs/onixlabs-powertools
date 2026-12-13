namespace OnixLabs.PowerTools.Tools.Http;

/// <summary>
/// Represents the HTTP status codes in the IANA HTTP Status Code Registry, with 418, which RFC 9110 reserves.
/// </summary>
internal static class HttpStatuses
{
    /// <summary>
    /// Gets every registered status code, in order.
    /// </summary>
    /// <value>The codes from 100 to 511.</value>
    public static IReadOnlyList<HttpStatus> All { get; } =
    [
        new(100, "Continue", "The server has the request's headers; the client should send the body.", "RFC 9110"),
        new(101, "Switching Protocols", "The server is switching to the protocol the client asked for in its Upgrade header, such as WebSocket.", "RFC 9110"),
        new(102, "Processing", "The server has the request and is working on it, but has no response yet (WebDAV).", "RFC 2518"),
        new(103, "Early Hints", "Headers the final response will probably have, sent early so the client can start preloading.", "RFC 8297"),

        new(200, "OK", "The request succeeded.", "RFC 9110"),
        new(201, "Created", "The request succeeded and created a resource, usually named by the Location header.", "RFC 9110"),
        new(202, "Accepted", "The request was accepted for processing, which hasn't finished yet.", "RFC 9110"),
        new(203, "Non-Authoritative Information", "Success, but a proxy has changed the response from the origin's.", "RFC 9110"),
        new(204, "No Content", "Success, with no body to return.", "RFC 9110"),
        new(205, "Reset Content", "Success; the client should reset the form or view that sent the request.", "RFC 9110"),
        new(206, "Partial Content", "Success, returning only the ranges the Range header asked for.", "RFC 9110"),
        new(207, "Multi-Status", "Several status codes, one per resource, in an XML body (WebDAV).", "RFC 4918"),
        new(208, "Already Reported", "This resource's members were already listed earlier in the same response (WebDAV).", "RFC 5842"),
        new(226, "IM Used", "Success, with instance manipulations, such as a delta, applied to the response.", "RFC 3229"),

        new(300, "Multiple Choices", "The resource has several representations; the client should choose one.", "RFC 9110"),
        new(301, "Moved Permanently", "The resource has a new permanent URL, in the Location header. Clients may change POST to GET.", "RFC 9110"),
        new(302, "Found", "The resource is temporarily at another URL. Clients may change POST to GET.", "RFC 9110"),
        new(303, "See Other", "Fetch the result from another URL with GET, as after a form is posted.", "RFC 9110"),
        new(304, "Not Modified", "The cached copy is still current, as a conditional request asked.", "RFC 9110"),
        new(305, "Use Proxy", "Deprecated: the resource had to be reached through a proxy.", "RFC 9110"),
        new(306, "(Unused)", "Reserved; it was once Switch Proxy.", "RFC 9110"),
        new(307, "Temporary Redirect", "The resource is temporarily at another URL; repeat the request there with the same method and body.", "RFC 9110"),
        new(308, "Permanent Redirect", "The resource has a new permanent URL; repeat the request there with the same method and body.", "RFC 9110"),

        new(400, "Bad Request", "The server can't process the request, as it's malformed.", "RFC 9110"),
        new(401, "Unauthorized", "The request needs authentication, which is missing or wrong; see the WWW-Authenticate header.", "RFC 9110"),
        new(402, "Payment Required", "Reserved for future use.", "RFC 9110"),
        new(403, "Forbidden", "The server understood the request but refuses it; authenticating won't help.", "RFC 9110"),
        new(404, "Not Found", "The server has nothing at this URL, or won't say whether it does.", "RFC 9110"),
        new(405, "Method Not Allowed", "The resource doesn't support this method; the Allow header lists those it does.", "RFC 9110"),
        new(406, "Not Acceptable", "No representation matches the request's Accept headers.", "RFC 9110"),
        new(407, "Proxy Authentication Required", "The request must first authenticate with the proxy.", "RFC 9110"),
        new(408, "Request Timeout", "The server gave up waiting for the client to finish the request.", "RFC 9110"),
        new(409, "Conflict", "The request conflicts with the resource's current state, as with an edit conflict.", "RFC 9110"),
        new(410, "Gone", "The resource is gone for good, with no forwarding address.", "RFC 9110"),
        new(411, "Length Required", "The request needs a Content-Length header.", "RFC 9110"),
        new(412, "Precondition Failed", "A condition in the request's headers, such as If-Match, isn't met.", "RFC 9110"),
        new(413, "Content Too Large", "The request's body is larger than the server will take.", "RFC 9110"),
        new(414, "URI Too Long", "The URL is longer than the server will process.", "RFC 9110"),
        new(415, "Unsupported Media Type", "The server doesn't support the body's format, given by Content-Type.", "RFC 9110"),
        new(416, "Range Not Satisfiable", "None of the ranges in the Range header overlap the resource.", "RFC 9110"),
        new(417, "Expectation Failed", "The server can't meet the request's Expect header.", "RFC 9110"),
        new(418, "(Unused)", "Reserved, after the joke \"I'm a teapot\" of RFC 2324 found its way into real software.", "RFC 9110"),
        new(421, "Misdirected Request", "The request reached a server that can't answer for this URL, as with a reused connection.", "RFC 9110"),
        new(422, "Unprocessable Content", "The request is well formed, but its content can't be processed, as when it fails validation.", "RFC 9110"),
        new(423, "Locked", "The resource is locked (WebDAV).", "RFC 4918"),
        new(424, "Failed Dependency", "The request failed because another it depended on failed (WebDAV).", "RFC 4918"),
        new(425, "Too Early", "The server won't risk processing a request that might be replayed, as from TLS early data.", "RFC 8470"),
        new(426, "Upgrade Required", "The client must switch to another protocol, given in the Upgrade header.", "RFC 9110"),
        new(428, "Precondition Required", "The request must be conditional, as with If-Match, to prevent lost updates.", "RFC 6585"),
        new(429, "Too Many Requests", "The client has sent too many requests; Retry-After may say when to try again.", "RFC 6585"),
        new(431, "Request Header Fields Too Large", "The request's headers, or one of them, are too large.", "RFC 6585"),
        new(451, "Unavailable For Legal Reasons", "The resource is withheld for legal reasons, such as a court order.", "RFC 7725"),

        new(500, "Internal Server Error", "The server hit an unexpected condition and couldn't complete the request.", "RFC 9110"),
        new(501, "Not Implemented", "The server doesn't support what the request needs, such as its method.", "RFC 9110"),
        new(502, "Bad Gateway", "A gateway or proxy got an invalid response from the server behind it.", "RFC 9110"),
        new(503, "Service Unavailable", "The server can't handle the request just now, as when overloaded or down for maintenance.", "RFC 9110"),
        new(504, "Gateway Timeout", "A gateway or proxy got no response in time from the server behind it.", "RFC 9110"),
        new(505, "HTTP Version Not Supported", "The server doesn't support the request's HTTP version.", "RFC 9110"),
        new(506, "Variant Also Negotiates", "The server's content negotiation is misconfigured and loops.", "RFC 2295"),
        new(507, "Insufficient Storage", "The server can't store what's needed to complete the request (WebDAV).", "RFC 4918"),
        new(508, "Loop Detected", "The server found an infinite loop while processing the request (WebDAV).", "RFC 5842"),
        new(510, "Not Extended (obsoleted)", "Further extensions to the request are needed. Its RFC is now historic.", "RFC 2774"),
        new(511, "Network Authentication Required", "The client must sign in to the network, as at a Wi-Fi portal.", "RFC 6585")
    ];
}
