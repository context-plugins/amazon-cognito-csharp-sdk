using System;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Enum;

namespace AmazonCognito.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAdminDisableProviderForUser>))]
public sealed class XAmzTargetAdminDisableProviderForUser : OpenStringEnum<XAmzTargetAdminDisableProviderForUser>
{
    private XAmzTargetAdminDisableProviderForUser(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAdminDisableProviderForUser AwsCognitoIdentityProviderServiceAdminDisableProviderForUser = new(
        "AWSCognitoIdentityProviderService.AdminDisableProviderForUser");

    public TResult Match<TResult>(Func<TResult> onAwsCognitoIdentityProviderServiceAdminDisableProviderForUser,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsCognitoIdentityProviderServiceAdminDisableProviderForUser => onAwsCognitoIdentityProviderServiceAdminDisableProviderForUser(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsCognitoIdentityProviderServiceAdminDisableProviderForUser, Action<string> otherwise)
    {
        if (this ==
            AwsCognitoIdentityProviderServiceAdminDisableProviderForUser) onAwsCognitoIdentityProviderServiceAdminDisableProviderForUser();
        else otherwise(Value);
    }
}
