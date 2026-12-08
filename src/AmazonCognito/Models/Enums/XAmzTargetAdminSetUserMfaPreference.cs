using System;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Enum;

namespace AmazonCognito.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAdminSetUserMfaPreference>))]
public sealed class XAmzTargetAdminSetUserMfaPreference : OpenStringEnum<XAmzTargetAdminSetUserMfaPreference>
{
    private XAmzTargetAdminSetUserMfaPreference(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAdminSetUserMfaPreference AwsCognitoIdentityProviderServiceAdminSetUserMfaPreference = new(
        "AWSCognitoIdentityProviderService.AdminSetUserMFAPreference");

    public TResult Match<TResult>(Func<TResult> onAwsCognitoIdentityProviderServiceAdminSetUserMfaPreference,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsCognitoIdentityProviderServiceAdminSetUserMfaPreference => onAwsCognitoIdentityProviderServiceAdminSetUserMfaPreference(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsCognitoIdentityProviderServiceAdminSetUserMfaPreference, Action<string> otherwise)
    {
        if (this ==
            AwsCognitoIdentityProviderServiceAdminSetUserMfaPreference) onAwsCognitoIdentityProviderServiceAdminSetUserMfaPreference();
        else otherwise(Value);
    }
}
