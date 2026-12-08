using System;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Enum;

namespace AmazonCognito.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetRespondToAuthChallenge>))]
public sealed class XAmzTargetRespondToAuthChallenge : OpenStringEnum<XAmzTargetRespondToAuthChallenge>
{
    private XAmzTargetRespondToAuthChallenge(string value) : base(value)
    {
    }

    public static readonly XAmzTargetRespondToAuthChallenge AwsCognitoIdentityProviderServiceRespondToAuthChallenge = new(
        "AWSCognitoIdentityProviderService.RespondToAuthChallenge");

    public TResult Match<TResult>(Func<TResult> onAwsCognitoIdentityProviderServiceRespondToAuthChallenge,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsCognitoIdentityProviderServiceRespondToAuthChallenge => onAwsCognitoIdentityProviderServiceRespondToAuthChallenge(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsCognitoIdentityProviderServiceRespondToAuthChallenge, Action<string> otherwise)
    {
        if (this ==
            AwsCognitoIdentityProviderServiceRespondToAuthChallenge) onAwsCognitoIdentityProviderServiceRespondToAuthChallenge();
        else otherwise(Value);
    }
}
