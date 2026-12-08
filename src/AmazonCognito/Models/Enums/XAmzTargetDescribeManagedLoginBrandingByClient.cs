using System;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Enum;

namespace AmazonCognito.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeManagedLoginBrandingByClient>))]
public sealed class XAmzTargetDescribeManagedLoginBrandingByClient : OpenStringEnum<XAmzTargetDescribeManagedLoginBrandingByClient>
{
    private XAmzTargetDescribeManagedLoginBrandingByClient(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeManagedLoginBrandingByClient AwsCognitoIdentityProviderServiceDescribeManagedLoginBrandingByClient = new(
        "AWSCognitoIdentityProviderService.DescribeManagedLoginBrandingByClient");

    public TResult Match<TResult>(Func<TResult> onAwsCognitoIdentityProviderServiceDescribeManagedLoginBrandingByClient,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsCognitoIdentityProviderServiceDescribeManagedLoginBrandingByClient => onAwsCognitoIdentityProviderServiceDescribeManagedLoginBrandingByClient(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsCognitoIdentityProviderServiceDescribeManagedLoginBrandingByClient,
        Action<string> otherwise)
    {
        if (this ==
            AwsCognitoIdentityProviderServiceDescribeManagedLoginBrandingByClient) onAwsCognitoIdentityProviderServiceDescribeManagedLoginBrandingByClient();
        else otherwise(Value);
    }
}
