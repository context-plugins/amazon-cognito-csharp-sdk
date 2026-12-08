using System;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Enum;

namespace AmazonCognito.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAdminUserGlobalSignOut>))]
public sealed class XAmzTargetAdminUserGlobalSignOut : OpenStringEnum<XAmzTargetAdminUserGlobalSignOut>
{
    private XAmzTargetAdminUserGlobalSignOut(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAdminUserGlobalSignOut AwsCognitoIdentityProviderServiceAdminUserGlobalSignOut = new(
        "AWSCognitoIdentityProviderService.AdminUserGlobalSignOut");

    public TResult Match<TResult>(Func<TResult> onAwsCognitoIdentityProviderServiceAdminUserGlobalSignOut,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsCognitoIdentityProviderServiceAdminUserGlobalSignOut => onAwsCognitoIdentityProviderServiceAdminUserGlobalSignOut(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsCognitoIdentityProviderServiceAdminUserGlobalSignOut, Action<string> otherwise)
    {
        if (this ==
            AwsCognitoIdentityProviderServiceAdminUserGlobalSignOut) onAwsCognitoIdentityProviderServiceAdminUserGlobalSignOut();
        else otherwise(Value);
    }
}
