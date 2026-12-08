using System;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Enum;

namespace AmazonCognito.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetUpdateUserPool>))]
public sealed class XAmzTargetUpdateUserPool : OpenStringEnum<XAmzTargetUpdateUserPool>
{
    private XAmzTargetUpdateUserPool(string value) : base(value)
    {
    }

    public static readonly XAmzTargetUpdateUserPool AwsCognitoIdentityProviderServiceUpdateUserPool = new(
        "AWSCognitoIdentityProviderService.UpdateUserPool");

    public TResult Match<TResult>(Func<TResult> onAwsCognitoIdentityProviderServiceUpdateUserPool,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsCognitoIdentityProviderServiceUpdateUserPool => onAwsCognitoIdentityProviderServiceUpdateUserPool(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsCognitoIdentityProviderServiceUpdateUserPool, Action<string> otherwise)
    {
        if (this ==
            AwsCognitoIdentityProviderServiceUpdateUserPool) onAwsCognitoIdentityProviderServiceUpdateUserPool();
        else otherwise(Value);
    }
}
