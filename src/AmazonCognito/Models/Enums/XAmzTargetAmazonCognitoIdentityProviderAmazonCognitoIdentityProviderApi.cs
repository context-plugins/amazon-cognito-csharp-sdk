using System;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Enum;

namespace AmazonCognito.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAmazonCognitoIdentityProviderAmazonCognitoIdentityProviderApi>))]
public sealed class XAmzTargetAmazonCognitoIdentityProviderAmazonCognitoIdentityProviderApi : OpenStringEnum<XAmzTargetAmazonCognitoIdentityProviderAmazonCognitoIdentityProviderApi>
{
    private XAmzTargetAmazonCognitoIdentityProviderAmazonCognitoIdentityProviderApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAmazonCognitoIdentityProviderAmazonCognitoIdentityProviderApi AwsCognitoIdentityProviderServiceAddCustomAttributes = new(
        "AWSCognitoIdentityProviderService.AddCustomAttributes");

    public TResult Match<TResult>(Func<TResult> onAwsCognitoIdentityProviderServiceAddCustomAttributes,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsCognitoIdentityProviderServiceAddCustomAttributes => onAwsCognitoIdentityProviderServiceAddCustomAttributes(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsCognitoIdentityProviderServiceAddCustomAttributes, Action<string> otherwise)
    {
        if (this ==
            AwsCognitoIdentityProviderServiceAddCustomAttributes) onAwsCognitoIdentityProviderServiceAddCustomAttributes();
        else otherwise(Value);
    }
}
