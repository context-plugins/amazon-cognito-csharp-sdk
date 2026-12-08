using System;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Enum;

namespace AmazonCognito.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetSignUp>))]
public sealed class XAmzTargetSignUp : OpenStringEnum<XAmzTargetSignUp>
{
    private XAmzTargetSignUp(string value) : base(value)
    {
    }

    public static readonly XAmzTargetSignUp AwsCognitoIdentityProviderServiceSignUp = new(
        "AWSCognitoIdentityProviderService.SignUp");

    public TResult Match<TResult>(Func<TResult> onAwsCognitoIdentityProviderServiceSignUp,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AwsCognitoIdentityProviderServiceSignUp => onAwsCognitoIdentityProviderServiceSignUp(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsCognitoIdentityProviderServiceSignUp, Action<string> otherwise)
    {
        if (this == AwsCognitoIdentityProviderServiceSignUp) onAwsCognitoIdentityProviderServiceSignUp();
        else otherwise(Value);
    }
}
