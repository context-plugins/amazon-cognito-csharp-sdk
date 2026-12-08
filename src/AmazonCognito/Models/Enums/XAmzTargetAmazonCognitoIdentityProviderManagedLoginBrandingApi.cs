using System;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Enum;

namespace AmazonCognito.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAmazonCognitoIdentityProviderManagedLoginBrandingApi>))]
public sealed class XAmzTargetAmazonCognitoIdentityProviderManagedLoginBrandingApi : OpenStringEnum<XAmzTargetAmazonCognitoIdentityProviderManagedLoginBrandingApi>
{
    private XAmzTargetAmazonCognitoIdentityProviderManagedLoginBrandingApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAmazonCognitoIdentityProviderManagedLoginBrandingApi AwsCognitoIdentityProviderServiceCreateManagedLoginBranding = new(
        "AWSCognitoIdentityProviderService.CreateManagedLoginBranding");

    public TResult Match<TResult>(Func<TResult> onAwsCognitoIdentityProviderServiceCreateManagedLoginBranding,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsCognitoIdentityProviderServiceCreateManagedLoginBranding => onAwsCognitoIdentityProviderServiceCreateManagedLoginBranding(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsCognitoIdentityProviderServiceCreateManagedLoginBranding, Action<string> otherwise)
    {
        if (this ==
            AwsCognitoIdentityProviderServiceCreateManagedLoginBranding) onAwsCognitoIdentityProviderServiceCreateManagedLoginBranding();
        else otherwise(Value);
    }
}
