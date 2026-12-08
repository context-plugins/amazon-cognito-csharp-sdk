using System;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Enum;

namespace AmazonCognito.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetUpdateTerms>))]
public sealed class XAmzTargetUpdateTerms : OpenStringEnum<XAmzTargetUpdateTerms>
{
    private XAmzTargetUpdateTerms(string value) : base(value)
    {
    }

    public static readonly XAmzTargetUpdateTerms AwsCognitoIdentityProviderServiceUpdateTerms = new(
        "AWSCognitoIdentityProviderService.UpdateTerms");

    public TResult Match<TResult>(Func<TResult> onAwsCognitoIdentityProviderServiceUpdateTerms,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsCognitoIdentityProviderServiceUpdateTerms => onAwsCognitoIdentityProviderServiceUpdateTerms(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsCognitoIdentityProviderServiceUpdateTerms, Action<string> otherwise)
    {
        if (this == AwsCognitoIdentityProviderServiceUpdateTerms) onAwsCognitoIdentityProviderServiceUpdateTerms();
        else otherwise(Value);
    }
}
