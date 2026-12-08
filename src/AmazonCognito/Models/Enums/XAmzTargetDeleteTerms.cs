using System;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Enum;

namespace AmazonCognito.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDeleteTerms>))]
public sealed class XAmzTargetDeleteTerms : OpenStringEnum<XAmzTargetDeleteTerms>
{
    private XAmzTargetDeleteTerms(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDeleteTerms AwsCognitoIdentityProviderServiceDeleteTerms = new(
        "AWSCognitoIdentityProviderService.DeleteTerms");

    public TResult Match<TResult>(Func<TResult> onAwsCognitoIdentityProviderServiceDeleteTerms,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsCognitoIdentityProviderServiceDeleteTerms => onAwsCognitoIdentityProviderServiceDeleteTerms(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsCognitoIdentityProviderServiceDeleteTerms, Action<string> otherwise)
    {
        if (this == AwsCognitoIdentityProviderServiceDeleteTerms) onAwsCognitoIdentityProviderServiceDeleteTerms();
        else otherwise(Value);
    }
}
