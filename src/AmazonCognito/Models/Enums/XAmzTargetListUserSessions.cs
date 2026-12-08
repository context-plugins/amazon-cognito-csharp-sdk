using System;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Enum;

namespace AmazonCognito.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListUserSessions>))]
public sealed class XAmzTargetListUserSessions : OpenStringEnum<XAmzTargetListUserSessions>
{
    private XAmzTargetListUserSessions(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListUserSessions AwsCognitoIdentityProviderServiceListUserSessions = new(
        "AWSCognitoIdentityProviderService.ListUserSessions");

    public TResult Match<TResult>(Func<TResult> onAwsCognitoIdentityProviderServiceListUserSessions,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsCognitoIdentityProviderServiceListUserSessions => onAwsCognitoIdentityProviderServiceListUserSessions(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsCognitoIdentityProviderServiceListUserSessions, Action<string> otherwise)
    {
        if (this ==
            AwsCognitoIdentityProviderServiceListUserSessions) onAwsCognitoIdentityProviderServiceListUserSessions();
        else otherwise(Value);
    }
}
