using System;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Enum;

namespace AmazonCognito.Models.Enums;

/// <summary>
/// The security policy for the custom domain. Defines the minimum TLS version and cipher suites that Amazon CloudFront supports when communicating with clients. For specific guidance, see Supported protocols and ciphers between viewers and CloudFront. Valid values are as follows: TLS_V1_3_2025 (strictest): A post-quantum-ready policy requiring TLS 1.3. It provides the strongest security posture and is ideal for workloads where all clients and browsers are updated to the latest versions. Supported protocols and ciphers for TLSv1.3_2025. TLS_V1_2_2021 (recommended): A post-quantum-ready policy whic
/// </summary>
[JsonConverter(typeof(StringEnumConverter<SecurityPolicy>))]
public sealed class SecurityPolicy : OpenStringEnum<SecurityPolicy>
{
    private SecurityPolicy(string value) : base(value)
    {
    }

    public static readonly SecurityPolicy TlsV1 = new("TLS_V1");

    public static readonly SecurityPolicy TlsV122021 = new("TLS_V1_2_2021");

    public static readonly SecurityPolicy TlsV132025 = new("TLS_V1_3_2025");

    public TResult Match<TResult>(Func<TResult> onTlsV1,
        Func<TResult> onTlsV122021,
        Func<TResult> onTlsV132025,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == TlsV1 => onTlsV1(),
            _ when this == TlsV122021 => onTlsV122021(),
            _ when this == TlsV132025 => onTlsV132025(),
            _ => otherwise(Value)
        };

    public void Match(Action onTlsV1, Action onTlsV122021, Action onTlsV132025, Action<string> otherwise)
    {
        if (this == TlsV1) onTlsV1();
        else if (this == TlsV122021) onTlsV122021();
        else if (this == TlsV132025) onTlsV132025();
        else otherwise(Value);
    }
}
