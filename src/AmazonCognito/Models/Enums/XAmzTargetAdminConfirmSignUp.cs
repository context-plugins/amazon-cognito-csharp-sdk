using System;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Enum;

namespace AmazonCognito.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAdminConfirmSignUp>))]
public sealed class XAmzTargetAdminConfirmSignUp : OpenStringEnum<XAmzTargetAdminConfirmSignUp>
{
    private XAmzTargetAdminConfirmSignUp(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAdminConfirmSignUp AwsCognitoIdentityProviderServiceAdminConfirmSignUp = new(
        "AWSCognitoIdentityProviderService.AdminConfirmSignUp");

    public TResult Match<TResult>(Func<TResult> onAwsCognitoIdentityProviderServiceAdminConfirmSignUp,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsCognitoIdentityProviderServiceAdminConfirmSignUp => onAwsCognitoIdentityProviderServiceAdminConfirmSignUp(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsCognitoIdentityProviderServiceAdminConfirmSignUp, Action<string> otherwise)
    {
        if (this ==
            AwsCognitoIdentityProviderServiceAdminConfirmSignUp) onAwsCognitoIdentityProviderServiceAdminConfirmSignUp();
        else otherwise(Value);
    }
}
