using System;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Enum;

namespace AmazonCognito.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAdminDeleteSoftwareToken>))]
public sealed class XAmzTargetAdminDeleteSoftwareToken : OpenStringEnum<XAmzTargetAdminDeleteSoftwareToken>
{
    private XAmzTargetAdminDeleteSoftwareToken(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAdminDeleteSoftwareToken AwsCognitoIdentityProviderServiceAdminDeleteSoftwareToken = new(
        "AWSCognitoIdentityProviderService.AdminDeleteSoftwareToken");

    public TResult Match<TResult>(Func<TResult> onAwsCognitoIdentityProviderServiceAdminDeleteSoftwareToken,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsCognitoIdentityProviderServiceAdminDeleteSoftwareToken => onAwsCognitoIdentityProviderServiceAdminDeleteSoftwareToken(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsCognitoIdentityProviderServiceAdminDeleteSoftwareToken, Action<string> otherwise)
    {
        if (this ==
            AwsCognitoIdentityProviderServiceAdminDeleteSoftwareToken) onAwsCognitoIdentityProviderServiceAdminDeleteSoftwareToken();
        else otherwise(Value);
    }
}
