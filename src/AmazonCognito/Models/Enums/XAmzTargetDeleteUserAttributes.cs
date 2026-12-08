using System;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Enum;

namespace AmazonCognito.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDeleteUserAttributes>))]
public sealed class XAmzTargetDeleteUserAttributes : OpenStringEnum<XAmzTargetDeleteUserAttributes>
{
    private XAmzTargetDeleteUserAttributes(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDeleteUserAttributes AwsCognitoIdentityProviderServiceDeleteUserAttributes = new(
        "AWSCognitoIdentityProviderService.DeleteUserAttributes");

    public TResult Match<TResult>(Func<TResult> onAwsCognitoIdentityProviderServiceDeleteUserAttributes,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsCognitoIdentityProviderServiceDeleteUserAttributes => onAwsCognitoIdentityProviderServiceDeleteUserAttributes(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsCognitoIdentityProviderServiceDeleteUserAttributes, Action<string> otherwise)
    {
        if (this ==
            AwsCognitoIdentityProviderServiceDeleteUserAttributes) onAwsCognitoIdentityProviderServiceDeleteUserAttributes();
        else otherwise(Value);
    }
}
