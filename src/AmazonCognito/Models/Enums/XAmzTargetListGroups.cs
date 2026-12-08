using System;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Enum;

namespace AmazonCognito.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListGroups>))]
public sealed class XAmzTargetListGroups : OpenStringEnum<XAmzTargetListGroups>
{
    private XAmzTargetListGroups(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListGroups AwsCognitoIdentityProviderServiceListGroups = new(
        "AWSCognitoIdentityProviderService.ListGroups");

    public TResult Match<TResult>(Func<TResult> onAwsCognitoIdentityProviderServiceListGroups,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsCognitoIdentityProviderServiceListGroups => onAwsCognitoIdentityProviderServiceListGroups(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsCognitoIdentityProviderServiceListGroups, Action<string> otherwise)
    {
        if (this == AwsCognitoIdentityProviderServiceListGroups) onAwsCognitoIdentityProviderServiceListGroups();
        else otherwise(Value);
    }
}
