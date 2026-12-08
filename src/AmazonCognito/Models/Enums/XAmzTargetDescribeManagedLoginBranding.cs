using System;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Enum;

namespace AmazonCognito.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeManagedLoginBranding>))]
public sealed class XAmzTargetDescribeManagedLoginBranding : OpenStringEnum<XAmzTargetDescribeManagedLoginBranding>
{
    private XAmzTargetDescribeManagedLoginBranding(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeManagedLoginBranding AwsCognitoIdentityProviderServiceDescribeManagedLoginBranding = new(
        "AWSCognitoIdentityProviderService.DescribeManagedLoginBranding");

    public TResult Match<TResult>(Func<TResult> onAwsCognitoIdentityProviderServiceDescribeManagedLoginBranding,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsCognitoIdentityProviderServiceDescribeManagedLoginBranding => onAwsCognitoIdentityProviderServiceDescribeManagedLoginBranding(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsCognitoIdentityProviderServiceDescribeManagedLoginBranding, Action<string> otherwise)
    {
        if (this ==
            AwsCognitoIdentityProviderServiceDescribeManagedLoginBranding) onAwsCognitoIdentityProviderServiceDescribeManagedLoginBranding();
        else otherwise(Value);
    }
}
