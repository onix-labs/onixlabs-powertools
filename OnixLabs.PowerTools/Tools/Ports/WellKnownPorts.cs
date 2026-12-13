namespace OnixLabs.PowerTools.Tools.Ports;

/// <summary>
/// Represents the network ports developers meet most: the IANA well-known and registered ports of common services, and some widely used
/// conventions, which are marked as such.
/// </summary>
internal static class WellKnownPorts
{
    /// <summary>
    /// Gets the ports, in order.
    /// </summary>
    /// <value>The ports, from 20 upwards.</value>
    public static IReadOnlyList<WellKnownPort> All { get; } =
    [
        new(20, "TCP", "FTP data", "File Transfer Protocol data channel."),
        new(21, "TCP", "FTP", "File Transfer Protocol control channel."),
        new(22, "TCP", "SSH", "Secure Shell remote login, also used by SFTP and scp."),
        new(23, "TCP", "Telnet", "Unencrypted remote login; replaced by SSH."),
        new(25, "TCP", "SMTP", "Mail transfer between servers."),
        new(53, "TCP/UDP", "DNS", "Domain Name System queries."),
        new(67, "UDP", "DHCP server", "Dynamic Host Configuration Protocol, server side."),
        new(68, "UDP", "DHCP client", "Dynamic Host Configuration Protocol, client side."),
        new(69, "UDP", "TFTP", "Trivial File Transfer Protocol, as for network booting."),
        new(80, "TCP", "HTTP", "Unencrypted web traffic."),
        new(88, "TCP/UDP", "Kerberos", "Kerberos authentication."),
        new(110, "TCP", "POP3", "Post Office Protocol mail retrieval."),
        new(123, "UDP", "NTP", "Network Time Protocol clock synchronisation."),
        new(135, "TCP", "MS RPC", "Microsoft RPC endpoint mapper."),
        new(137, "UDP", "NetBIOS name", "NetBIOS name service."),
        new(139, "TCP", "NetBIOS session", "NetBIOS session service, used by older SMB."),
        new(143, "TCP", "IMAP", "Internet Message Access Protocol mail retrieval."),
        new(161, "UDP", "SNMP", "Simple Network Management Protocol queries."),
        new(162, "UDP", "SNMP traps", "Simple Network Management Protocol notifications."),
        new(179, "TCP", "BGP", "Border Gateway Protocol routing between networks."),
        new(389, "TCP", "LDAP", "Lightweight Directory Access Protocol."),
        new(443, "TCP/UDP", "HTTPS", "Web traffic over TLS; over UDP, HTTP/3 (QUIC)."),
        new(445, "TCP", "SMB", "Windows file sharing (Server Message Block)."),
        new(465, "TCP", "SMTPS", "Mail submission over implicit TLS."),
        new(514, "UDP", "Syslog", "System logging."),
        new(587, "TCP", "Mail submission", "Mail submission from clients, upgraded with STARTTLS."),
        new(636, "TCP", "LDAPS", "LDAP over TLS."),
        new(853, "TCP", "DNS over TLS", "Encrypted DNS queries."),
        new(873, "TCP", "rsync", "rsync file synchronisation daemon."),
        new(993, "TCP", "IMAPS", "IMAP over TLS."),
        new(995, "TCP", "POP3S", "POP3 over TLS."),
        new(1080, "TCP", "SOCKS", "SOCKS proxy."),
        new(1194, "TCP/UDP", "OpenVPN", "OpenVPN tunnels."),
        new(1433, "TCP", "SQL Server", "Microsoft SQL Server."),
        new(1521, "TCP", "Oracle", "Oracle Database listener's default; IANA registers 2483 and 2484 for Oracle instead.", IsConvention: true),
        new(1883, "TCP", "MQTT", "MQTT messaging, unencrypted."),
        new(2049, "TCP/UDP", "NFS", "Network File System."),
        new(2375, "TCP", "Docker", "Docker Engine API, unencrypted; never expose it."),
        new(2376, "TCP", "Docker over TLS", "Docker Engine API over TLS."),
        new(2379, "TCP", "etcd client", "etcd client requests, as from Kubernetes."),
        new(2380, "TCP", "etcd peer", "etcd cluster members talking to each other."),
        new(3000, "TCP", "Development server", "A common default for local development servers, such as Node.js apps.", IsConvention: true),
        new(3306, "TCP", "MySQL", "MySQL and MariaDB."),
        new(3389, "TCP/UDP", "RDP", "Windows Remote Desktop."),
        new(4222, "TCP", "NATS", "NATS messaging clients.", IsConvention: true),
        new(5000, "TCP", "Development server", "A common default for local development servers, such as ASP.NET Core and Flask.", IsConvention: true),
        new(5060, "TCP/UDP", "SIP", "Session Initiation Protocol, for voice and video calls."),
        new(5061, "TCP", "SIP over TLS", "Session Initiation Protocol over TLS."),
        new(5222, "TCP", "XMPP", "XMPP (Jabber) client connections."),
        new(5353, "UDP", "mDNS", "Multicast DNS, as for Bonjour."),
        new(5432, "TCP", "PostgreSQL", "PostgreSQL."),
        new(5672, "TCP", "AMQP", "AMQP messaging, as for RabbitMQ."),
        new(5900, "TCP", "VNC", "Virtual Network Computing remote desktop."),
        new(6379, "TCP", "Redis", "Redis and Valkey."),
        new(6443, "TCP", "Kubernetes API", "The Kubernetes API server.", IsConvention: true),
        new(8080, "TCP", "HTTP alternative", "A common second HTTP port, as for proxies and application servers."),
        new(8443, "TCP", "HTTPS alternative", "A common second HTTPS port.", IsConvention: true),
        new(8883, "TCP", "MQTT over TLS", "MQTT messaging over TLS."),
        new(9042, "TCP", "Cassandra", "Apache Cassandra clients.", IsConvention: true),
        new(9092, "TCP", "Kafka", "Apache Kafka brokers.", IsConvention: true),
        new(9200, "TCP", "Elasticsearch", "Elasticsearch and OpenSearch REST API.", IsConvention: true),
        new(9418, "TCP", "Git", "The git:// protocol."),
        new(10250, "TCP", "kubelet", "The Kubernetes kubelet API.", IsConvention: true),
        new(11211, "TCP/UDP", "Memcached", "Memcached."),
        new(15672, "TCP", "RabbitMQ management", "RabbitMQ's management web interface.", IsConvention: true),
        new(27017, "TCP", "MongoDB", "MongoDB."),
        new(51820, "UDP", "WireGuard", "WireGuard VPN tunnels.", IsConvention: true)
    ];
}
