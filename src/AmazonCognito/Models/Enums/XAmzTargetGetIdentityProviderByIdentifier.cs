using System;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Enum;

namespace AmazonCognito.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetGetIdentityProviderByIdentifier>))]
public sealed class XAmzTargetGetIdentityProviderByIdentifier : OpenStringEnum<XAmzTargetGetIdentityProviderByIdentifier>
{
    private XAmzTargetGetIdentityProviderByIdentifier(string value) : base(value)
    {
    }

    public static readonly XAmzTargetGetIdentityProviderByIdentifier AwsCognitoIdentityProviderServiceGetIdentityProviderByIdentifier = new(
        "AWSCognitoIdentityProviderService.GetIdentityProviderByIdentifier");

    public TResult Match<TResult>(Func<TResult> onAwsCognitoIdentityProviderServiceGetIdentityProviderByIdentifier,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsCognitoIdentityProviderServiceGetIdentityProviderByIdentifier => onAwsCognitoIdentityProviderServiceGetIdentityProviderByIdentifier(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsCognitoIdentityProviderServiceGetIdentityProviderByIdentifier,
        Action<string> otherwise)
    {
        if (this ==
            AwsCognitoIdentityProviderServiceGetIdentityProviderByIdentifier) onAwsCognitoIdentityProviderServiceGetIdentityProviderByIdentifier();
        else otherwise(Value);
    }
}
