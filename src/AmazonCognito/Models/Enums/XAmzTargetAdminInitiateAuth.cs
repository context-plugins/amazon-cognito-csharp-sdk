using System;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Enum;

namespace AmazonCognito.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAdminInitiateAuth>))]
public sealed class XAmzTargetAdminInitiateAuth : OpenStringEnum<XAmzTargetAdminInitiateAuth>
{
    private XAmzTargetAdminInitiateAuth(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAdminInitiateAuth AwsCognitoIdentityProviderServiceAdminInitiateAuth = new(
        "AWSCognitoIdentityProviderService.AdminInitiateAuth");

    public TResult Match<TResult>(Func<TResult> onAwsCognitoIdentityProviderServiceAdminInitiateAuth,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsCognitoIdentityProviderServiceAdminInitiateAuth => onAwsCognitoIdentityProviderServiceAdminInitiateAuth(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsCognitoIdentityProviderServiceAdminInitiateAuth, Action<string> otherwise)
    {
        if (this ==
            AwsCognitoIdentityProviderServiceAdminInitiateAuth) onAwsCognitoIdentityProviderServiceAdminInitiateAuth();
        else otherwise(Value);
    }
}
