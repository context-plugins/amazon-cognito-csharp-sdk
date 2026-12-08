using System;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Enum;

namespace AmazonCognito.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetGetProvisionedLimit>))]
public sealed class XAmzTargetGetProvisionedLimit : OpenStringEnum<XAmzTargetGetProvisionedLimit>
{
    private XAmzTargetGetProvisionedLimit(string value) : base(value)
    {
    }

    public static readonly XAmzTargetGetProvisionedLimit AwsCognitoIdentityProviderServiceGetProvisionedLimit = new(
        "AWSCognitoIdentityProviderService.GetProvisionedLimit");

    public TResult Match<TResult>(Func<TResult> onAwsCognitoIdentityProviderServiceGetProvisionedLimit,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsCognitoIdentityProviderServiceGetProvisionedLimit => onAwsCognitoIdentityProviderServiceGetProvisionedLimit(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsCognitoIdentityProviderServiceGetProvisionedLimit, Action<string> otherwise)
    {
        if (this ==
            AwsCognitoIdentityProviderServiceGetProvisionedLimit) onAwsCognitoIdentityProviderServiceGetProvisionedLimit();
        else otherwise(Value);
    }
}
