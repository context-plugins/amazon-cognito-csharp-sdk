using System;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Enum;

namespace AmazonCognito.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAdminLinkProviderForUser>))]
public sealed class XAmzTargetAdminLinkProviderForUser : OpenStringEnum<XAmzTargetAdminLinkProviderForUser>
{
    private XAmzTargetAdminLinkProviderForUser(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAdminLinkProviderForUser AwsCognitoIdentityProviderServiceAdminLinkProviderForUser = new(
        "AWSCognitoIdentityProviderService.AdminLinkProviderForUser");

    public TResult Match<TResult>(Func<TResult> onAwsCognitoIdentityProviderServiceAdminLinkProviderForUser,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsCognitoIdentityProviderServiceAdminLinkProviderForUser => onAwsCognitoIdentityProviderServiceAdminLinkProviderForUser(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsCognitoIdentityProviderServiceAdminLinkProviderForUser, Action<string> otherwise)
    {
        if (this ==
            AwsCognitoIdentityProviderServiceAdminLinkProviderForUser) onAwsCognitoIdentityProviderServiceAdminLinkProviderForUser();
        else otherwise(Value);
    }
}
