using System;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Enum;

namespace AmazonCognito.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAdminRespondToAuthChallenge>))]
public sealed class XAmzTargetAdminRespondToAuthChallenge : OpenStringEnum<XAmzTargetAdminRespondToAuthChallenge>
{
    private XAmzTargetAdminRespondToAuthChallenge(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAdminRespondToAuthChallenge AwsCognitoIdentityProviderServiceAdminRespondToAuthChallenge = new(
        "AWSCognitoIdentityProviderService.AdminRespondToAuthChallenge");

    public TResult Match<TResult>(Func<TResult> onAwsCognitoIdentityProviderServiceAdminRespondToAuthChallenge,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsCognitoIdentityProviderServiceAdminRespondToAuthChallenge => onAwsCognitoIdentityProviderServiceAdminRespondToAuthChallenge(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsCognitoIdentityProviderServiceAdminRespondToAuthChallenge, Action<string> otherwise)
    {
        if (this ==
            AwsCognitoIdentityProviderServiceAdminRespondToAuthChallenge) onAwsCognitoIdentityProviderServiceAdminRespondToAuthChallenge();
        else otherwise(Value);
    }
}
