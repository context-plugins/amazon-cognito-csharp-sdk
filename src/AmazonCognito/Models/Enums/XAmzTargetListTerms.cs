using System;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Enum;

namespace AmazonCognito.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListTerms>))]
public sealed class XAmzTargetListTerms : OpenStringEnum<XAmzTargetListTerms>
{
    private XAmzTargetListTerms(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListTerms AwsCognitoIdentityProviderServiceListTerms = new(
        "AWSCognitoIdentityProviderService.ListTerms");

    public TResult Match<TResult>(Func<TResult> onAwsCognitoIdentityProviderServiceListTerms,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AwsCognitoIdentityProviderServiceListTerms => onAwsCognitoIdentityProviderServiceListTerms(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsCognitoIdentityProviderServiceListTerms, Action<string> otherwise)
    {
        if (this == AwsCognitoIdentityProviderServiceListTerms) onAwsCognitoIdentityProviderServiceListTerms();
        else otherwise(Value);
    }
}
