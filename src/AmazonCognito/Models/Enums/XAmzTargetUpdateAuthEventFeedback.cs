using System;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Enum;

namespace AmazonCognito.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetUpdateAuthEventFeedback>))]
public sealed class XAmzTargetUpdateAuthEventFeedback : OpenStringEnum<XAmzTargetUpdateAuthEventFeedback>
{
    private XAmzTargetUpdateAuthEventFeedback(string value) : base(value)
    {
    }

    public static readonly XAmzTargetUpdateAuthEventFeedback AwsCognitoIdentityProviderServiceUpdateAuthEventFeedback = new(
        "AWSCognitoIdentityProviderService.UpdateAuthEventFeedback");

    public TResult Match<TResult>(Func<TResult> onAwsCognitoIdentityProviderServiceUpdateAuthEventFeedback,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsCognitoIdentityProviderServiceUpdateAuthEventFeedback => onAwsCognitoIdentityProviderServiceUpdateAuthEventFeedback(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsCognitoIdentityProviderServiceUpdateAuthEventFeedback, Action<string> otherwise)
    {
        if (this ==
            AwsCognitoIdentityProviderServiceUpdateAuthEventFeedback) onAwsCognitoIdentityProviderServiceUpdateAuthEventFeedback();
        else otherwise(Value);
    }
}
