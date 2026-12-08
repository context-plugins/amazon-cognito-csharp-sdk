using System;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Enum;

namespace AmazonCognito.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetUpdateUserAttributes>))]
public sealed class XAmzTargetUpdateUserAttributes : OpenStringEnum<XAmzTargetUpdateUserAttributes>
{
    private XAmzTargetUpdateUserAttributes(string value) : base(value)
    {
    }

    public static readonly XAmzTargetUpdateUserAttributes AwsCognitoIdentityProviderServiceUpdateUserAttributes = new(
        "AWSCognitoIdentityProviderService.UpdateUserAttributes");

    public TResult Match<TResult>(Func<TResult> onAwsCognitoIdentityProviderServiceUpdateUserAttributes,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsCognitoIdentityProviderServiceUpdateUserAttributes => onAwsCognitoIdentityProviderServiceUpdateUserAttributes(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsCognitoIdentityProviderServiceUpdateUserAttributes, Action<string> otherwise)
    {
        if (this ==
            AwsCognitoIdentityProviderServiceUpdateUserAttributes) onAwsCognitoIdentityProviderServiceUpdateUserAttributes();
        else otherwise(Value);
    }
}
