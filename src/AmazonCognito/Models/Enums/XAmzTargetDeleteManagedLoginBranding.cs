using System;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Enum;

namespace AmazonCognito.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDeleteManagedLoginBranding>))]
public sealed class XAmzTargetDeleteManagedLoginBranding : OpenStringEnum<XAmzTargetDeleteManagedLoginBranding>
{
    private XAmzTargetDeleteManagedLoginBranding(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDeleteManagedLoginBranding AwsCognitoIdentityProviderServiceDeleteManagedLoginBranding = new(
        "AWSCognitoIdentityProviderService.DeleteManagedLoginBranding");

    public TResult Match<TResult>(Func<TResult> onAwsCognitoIdentityProviderServiceDeleteManagedLoginBranding,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsCognitoIdentityProviderServiceDeleteManagedLoginBranding => onAwsCognitoIdentityProviderServiceDeleteManagedLoginBranding(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsCognitoIdentityProviderServiceDeleteManagedLoginBranding, Action<string> otherwise)
    {
        if (this ==
            AwsCognitoIdentityProviderServiceDeleteManagedLoginBranding) onAwsCognitoIdentityProviderServiceDeleteManagedLoginBranding();
        else otherwise(Value);
    }
}
