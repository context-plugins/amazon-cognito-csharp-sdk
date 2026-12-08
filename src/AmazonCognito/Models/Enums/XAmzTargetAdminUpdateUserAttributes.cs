using System;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Enum;

namespace AmazonCognito.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAdminUpdateUserAttributes>))]
public sealed class XAmzTargetAdminUpdateUserAttributes : OpenStringEnum<XAmzTargetAdminUpdateUserAttributes>
{
    private XAmzTargetAdminUpdateUserAttributes(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAdminUpdateUserAttributes AwsCognitoIdentityProviderServiceAdminUpdateUserAttributes = new(
        "AWSCognitoIdentityProviderService.AdminUpdateUserAttributes");

    public TResult Match<TResult>(Func<TResult> onAwsCognitoIdentityProviderServiceAdminUpdateUserAttributes,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsCognitoIdentityProviderServiceAdminUpdateUserAttributes => onAwsCognitoIdentityProviderServiceAdminUpdateUserAttributes(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsCognitoIdentityProviderServiceAdminUpdateUserAttributes, Action<string> otherwise)
    {
        if (this ==
            AwsCognitoIdentityProviderServiceAdminUpdateUserAttributes) onAwsCognitoIdentityProviderServiceAdminUpdateUserAttributes();
        else otherwise(Value);
    }
}
