using System;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Enum;

namespace AmazonCognito.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAdminDeleteUserAttributes>))]
public sealed class XAmzTargetAdminDeleteUserAttributes : OpenStringEnum<XAmzTargetAdminDeleteUserAttributes>
{
    private XAmzTargetAdminDeleteUserAttributes(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAdminDeleteUserAttributes AwsCognitoIdentityProviderServiceAdminDeleteUserAttributes = new(
        "AWSCognitoIdentityProviderService.AdminDeleteUserAttributes");

    public TResult Match<TResult>(Func<TResult> onAwsCognitoIdentityProviderServiceAdminDeleteUserAttributes,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsCognitoIdentityProviderServiceAdminDeleteUserAttributes => onAwsCognitoIdentityProviderServiceAdminDeleteUserAttributes(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsCognitoIdentityProviderServiceAdminDeleteUserAttributes, Action<string> otherwise)
    {
        if (this ==
            AwsCognitoIdentityProviderServiceAdminDeleteUserAttributes) onAwsCognitoIdentityProviderServiceAdminDeleteUserAttributes();
        else otherwise(Value);
    }
}
