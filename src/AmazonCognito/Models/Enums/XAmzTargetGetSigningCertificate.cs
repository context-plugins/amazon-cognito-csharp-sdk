using System;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Enum;

namespace AmazonCognito.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetGetSigningCertificate>))]
public sealed class XAmzTargetGetSigningCertificate : OpenStringEnum<XAmzTargetGetSigningCertificate>
{
    private XAmzTargetGetSigningCertificate(string value) : base(value)
    {
    }

    public static readonly XAmzTargetGetSigningCertificate AwsCognitoIdentityProviderServiceGetSigningCertificate = new(
        "AWSCognitoIdentityProviderService.GetSigningCertificate");

    public TResult Match<TResult>(Func<TResult> onAwsCognitoIdentityProviderServiceGetSigningCertificate,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsCognitoIdentityProviderServiceGetSigningCertificate => onAwsCognitoIdentityProviderServiceGetSigningCertificate(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsCognitoIdentityProviderServiceGetSigningCertificate, Action<string> otherwise)
    {
        if (this ==
            AwsCognitoIdentityProviderServiceGetSigningCertificate) onAwsCognitoIdentityProviderServiceGetSigningCertificate();
        else otherwise(Value);
    }
}
