using System;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Enum;

namespace AmazonCognito.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetSetUiCustomization>))]
public sealed class XAmzTargetSetUiCustomization : OpenStringEnum<XAmzTargetSetUiCustomization>
{
    private XAmzTargetSetUiCustomization(string value) : base(value)
    {
    }

    public static readonly XAmzTargetSetUiCustomization AwsCognitoIdentityProviderServiceSetUiCustomization = new(
        "AWSCognitoIdentityProviderService.SetUICustomization");

    public TResult Match<TResult>(Func<TResult> onAwsCognitoIdentityProviderServiceSetUiCustomization,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsCognitoIdentityProviderServiceSetUiCustomization => onAwsCognitoIdentityProviderServiceSetUiCustomization(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsCognitoIdentityProviderServiceSetUiCustomization, Action<string> otherwise)
    {
        if (this ==
            AwsCognitoIdentityProviderServiceSetUiCustomization) onAwsCognitoIdentityProviderServiceSetUiCustomization();
        else otherwise(Value);
    }
}
