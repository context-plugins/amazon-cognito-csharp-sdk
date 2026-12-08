using System;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Enum;

namespace AmazonCognito.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAmazonCognitoIdentityProviderTermApi>))]
public sealed class XAmzTargetAmazonCognitoIdentityProviderTermApi : OpenStringEnum<XAmzTargetAmazonCognitoIdentityProviderTermApi>
{
    private XAmzTargetAmazonCognitoIdentityProviderTermApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAmazonCognitoIdentityProviderTermApi AwsCognitoIdentityProviderServiceCreateTerms = new(
        "AWSCognitoIdentityProviderService.CreateTerms");

    public TResult Match<TResult>(Func<TResult> onAwsCognitoIdentityProviderServiceCreateTerms,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsCognitoIdentityProviderServiceCreateTerms => onAwsCognitoIdentityProviderServiceCreateTerms(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsCognitoIdentityProviderServiceCreateTerms, Action<string> otherwise)
    {
        if (this == AwsCognitoIdentityProviderServiceCreateTerms) onAwsCognitoIdentityProviderServiceCreateTerms();
        else otherwise(Value);
    }
}
