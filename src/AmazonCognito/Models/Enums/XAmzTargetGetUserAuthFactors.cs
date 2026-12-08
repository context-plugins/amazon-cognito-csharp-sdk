using System;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Enum;

namespace AmazonCognito.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetGetUserAuthFactors>))]
public sealed class XAmzTargetGetUserAuthFactors : OpenStringEnum<XAmzTargetGetUserAuthFactors>
{
    private XAmzTargetGetUserAuthFactors(string value) : base(value)
    {
    }

    public static readonly XAmzTargetGetUserAuthFactors AwsCognitoIdentityProviderServiceGetUserAuthFactors = new(
        "AWSCognitoIdentityProviderService.GetUserAuthFactors");

    public TResult Match<TResult>(Func<TResult> onAwsCognitoIdentityProviderServiceGetUserAuthFactors,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsCognitoIdentityProviderServiceGetUserAuthFactors => onAwsCognitoIdentityProviderServiceGetUserAuthFactors(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsCognitoIdentityProviderServiceGetUserAuthFactors, Action<string> otherwise)
    {
        if (this ==
            AwsCognitoIdentityProviderServiceGetUserAuthFactors) onAwsCognitoIdentityProviderServiceGetUserAuthFactors();
        else otherwise(Value);
    }
}
