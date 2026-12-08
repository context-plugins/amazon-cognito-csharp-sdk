using System;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Enum;

namespace AmazonCognito.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetVerifyUserAttribute>))]
public sealed class XAmzTargetVerifyUserAttribute : OpenStringEnum<XAmzTargetVerifyUserAttribute>
{
    private XAmzTargetVerifyUserAttribute(string value) : base(value)
    {
    }

    public static readonly XAmzTargetVerifyUserAttribute AwsCognitoIdentityProviderServiceVerifyUserAttribute = new(
        "AWSCognitoIdentityProviderService.VerifyUserAttribute");

    public TResult Match<TResult>(Func<TResult> onAwsCognitoIdentityProviderServiceVerifyUserAttribute,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsCognitoIdentityProviderServiceVerifyUserAttribute => onAwsCognitoIdentityProviderServiceVerifyUserAttribute(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsCognitoIdentityProviderServiceVerifyUserAttribute, Action<string> otherwise)
    {
        if (this ==
            AwsCognitoIdentityProviderServiceVerifyUserAttribute) onAwsCognitoIdentityProviderServiceVerifyUserAttribute();
        else otherwise(Value);
    }
}
