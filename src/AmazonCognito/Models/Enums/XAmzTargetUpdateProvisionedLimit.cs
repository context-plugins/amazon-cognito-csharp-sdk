using System;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Enum;

namespace AmazonCognito.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetUpdateProvisionedLimit>))]
public sealed class XAmzTargetUpdateProvisionedLimit : OpenStringEnum<XAmzTargetUpdateProvisionedLimit>
{
    private XAmzTargetUpdateProvisionedLimit(string value) : base(value)
    {
    }

    public static readonly XAmzTargetUpdateProvisionedLimit AwsCognitoIdentityProviderServiceUpdateProvisionedLimit = new(
        "AWSCognitoIdentityProviderService.UpdateProvisionedLimit");

    public TResult Match<TResult>(Func<TResult> onAwsCognitoIdentityProviderServiceUpdateProvisionedLimit,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsCognitoIdentityProviderServiceUpdateProvisionedLimit => onAwsCognitoIdentityProviderServiceUpdateProvisionedLimit(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsCognitoIdentityProviderServiceUpdateProvisionedLimit, Action<string> otherwise)
    {
        if (this ==
            AwsCognitoIdentityProviderServiceUpdateProvisionedLimit) onAwsCognitoIdentityProviderServiceUpdateProvisionedLimit();
        else otherwise(Value);
    }
}
