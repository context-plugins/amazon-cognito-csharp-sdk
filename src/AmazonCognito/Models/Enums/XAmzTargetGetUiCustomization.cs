using System;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Enum;

namespace AmazonCognito.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetGetUiCustomization>))]
public sealed class XAmzTargetGetUiCustomization : OpenStringEnum<XAmzTargetGetUiCustomization>
{
    private XAmzTargetGetUiCustomization(string value) : base(value)
    {
    }

    public static readonly XAmzTargetGetUiCustomization AwsCognitoIdentityProviderServiceGetUiCustomization = new(
        "AWSCognitoIdentityProviderService.GetUICustomization");

    public TResult Match<TResult>(Func<TResult> onAwsCognitoIdentityProviderServiceGetUiCustomization,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsCognitoIdentityProviderServiceGetUiCustomization => onAwsCognitoIdentityProviderServiceGetUiCustomization(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsCognitoIdentityProviderServiceGetUiCustomization, Action<string> otherwise)
    {
        if (this ==
            AwsCognitoIdentityProviderServiceGetUiCustomization) onAwsCognitoIdentityProviderServiceGetUiCustomization();
        else otherwise(Value);
    }
}
