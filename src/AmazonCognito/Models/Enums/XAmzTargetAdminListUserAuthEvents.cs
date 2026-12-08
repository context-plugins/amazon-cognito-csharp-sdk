using System;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Enum;

namespace AmazonCognito.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAdminListUserAuthEvents>))]
public sealed class XAmzTargetAdminListUserAuthEvents : OpenStringEnum<XAmzTargetAdminListUserAuthEvents>
{
    private XAmzTargetAdminListUserAuthEvents(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAdminListUserAuthEvents AwsCognitoIdentityProviderServiceAdminListUserAuthEvents = new(
        "AWSCognitoIdentityProviderService.AdminListUserAuthEvents");

    public TResult Match<TResult>(Func<TResult> onAwsCognitoIdentityProviderServiceAdminListUserAuthEvents,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsCognitoIdentityProviderServiceAdminListUserAuthEvents => onAwsCognitoIdentityProviderServiceAdminListUserAuthEvents(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsCognitoIdentityProviderServiceAdminListUserAuthEvents, Action<string> otherwise)
    {
        if (this ==
            AwsCognitoIdentityProviderServiceAdminListUserAuthEvents) onAwsCognitoIdentityProviderServiceAdminListUserAuthEvents();
        else otherwise(Value);
    }
}
