using System;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Enum;

namespace AmazonCognito.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetSetUserMfaPreference>))]
public sealed class XAmzTargetSetUserMfaPreference : OpenStringEnum<XAmzTargetSetUserMfaPreference>
{
    private XAmzTargetSetUserMfaPreference(string value) : base(value)
    {
    }

    public static readonly XAmzTargetSetUserMfaPreference AwsCognitoIdentityProviderServiceSetUserMfaPreference = new(
        "AWSCognitoIdentityProviderService.SetUserMFAPreference");

    public TResult Match<TResult>(Func<TResult> onAwsCognitoIdentityProviderServiceSetUserMfaPreference,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsCognitoIdentityProviderServiceSetUserMfaPreference => onAwsCognitoIdentityProviderServiceSetUserMfaPreference(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsCognitoIdentityProviderServiceSetUserMfaPreference, Action<string> otherwise)
    {
        if (this ==
            AwsCognitoIdentityProviderServiceSetUserMfaPreference) onAwsCognitoIdentityProviderServiceSetUserMfaPreference();
        else otherwise(Value);
    }
}
