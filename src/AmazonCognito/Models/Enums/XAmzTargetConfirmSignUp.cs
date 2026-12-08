using System;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Enum;

namespace AmazonCognito.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetConfirmSignUp>))]
public sealed class XAmzTargetConfirmSignUp : OpenStringEnum<XAmzTargetConfirmSignUp>
{
    private XAmzTargetConfirmSignUp(string value) : base(value)
    {
    }

    public static readonly XAmzTargetConfirmSignUp AwsCognitoIdentityProviderServiceConfirmSignUp = new(
        "AWSCognitoIdentityProviderService.ConfirmSignUp");

    public TResult Match<TResult>(Func<TResult> onAwsCognitoIdentityProviderServiceConfirmSignUp,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsCognitoIdentityProviderServiceConfirmSignUp => onAwsCognitoIdentityProviderServiceConfirmSignUp(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsCognitoIdentityProviderServiceConfirmSignUp, Action<string> otherwise)
    {
        if (this == AwsCognitoIdentityProviderServiceConfirmSignUp) onAwsCognitoIdentityProviderServiceConfirmSignUp();
        else otherwise(Value);
    }
}
