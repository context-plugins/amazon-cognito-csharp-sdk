using System;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Enum;

namespace AmazonCognito.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAdminUpdateAuthEventFeedback>))]
public sealed class XAmzTargetAdminUpdateAuthEventFeedback : OpenStringEnum<XAmzTargetAdminUpdateAuthEventFeedback>
{
    private XAmzTargetAdminUpdateAuthEventFeedback(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAdminUpdateAuthEventFeedback AwsCognitoIdentityProviderServiceAdminUpdateAuthEventFeedback = new(
        "AWSCognitoIdentityProviderService.AdminUpdateAuthEventFeedback");

    public TResult Match<TResult>(Func<TResult> onAwsCognitoIdentityProviderServiceAdminUpdateAuthEventFeedback,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsCognitoIdentityProviderServiceAdminUpdateAuthEventFeedback => onAwsCognitoIdentityProviderServiceAdminUpdateAuthEventFeedback(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsCognitoIdentityProviderServiceAdminUpdateAuthEventFeedback, Action<string> otherwise)
    {
        if (this ==
            AwsCognitoIdentityProviderServiceAdminUpdateAuthEventFeedback) onAwsCognitoIdentityProviderServiceAdminUpdateAuthEventFeedback();
        else otherwise(Value);
    }
}
