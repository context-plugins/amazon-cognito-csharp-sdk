using System;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Enum;

namespace AmazonCognito.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetUpdateManagedLoginBranding>))]
public sealed class XAmzTargetUpdateManagedLoginBranding : OpenStringEnum<XAmzTargetUpdateManagedLoginBranding>
{
    private XAmzTargetUpdateManagedLoginBranding(string value) : base(value)
    {
    }

    public static readonly XAmzTargetUpdateManagedLoginBranding AwsCognitoIdentityProviderServiceUpdateManagedLoginBranding = new(
        "AWSCognitoIdentityProviderService.UpdateManagedLoginBranding");

    public TResult Match<TResult>(Func<TResult> onAwsCognitoIdentityProviderServiceUpdateManagedLoginBranding,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsCognitoIdentityProviderServiceUpdateManagedLoginBranding => onAwsCognitoIdentityProviderServiceUpdateManagedLoginBranding(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsCognitoIdentityProviderServiceUpdateManagedLoginBranding, Action<string> otherwise)
    {
        if (this ==
            AwsCognitoIdentityProviderServiceUpdateManagedLoginBranding) onAwsCognitoIdentityProviderServiceUpdateManagedLoginBranding();
        else otherwise(Value);
    }
}
