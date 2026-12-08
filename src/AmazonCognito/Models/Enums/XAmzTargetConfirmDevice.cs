using System;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Enum;

namespace AmazonCognito.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetConfirmDevice>))]
public sealed class XAmzTargetConfirmDevice : OpenStringEnum<XAmzTargetConfirmDevice>
{
    private XAmzTargetConfirmDevice(string value) : base(value)
    {
    }

    public static readonly XAmzTargetConfirmDevice AwsCognitoIdentityProviderServiceConfirmDevice = new(
        "AWSCognitoIdentityProviderService.ConfirmDevice");

    public TResult Match<TResult>(Func<TResult> onAwsCognitoIdentityProviderServiceConfirmDevice,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsCognitoIdentityProviderServiceConfirmDevice => onAwsCognitoIdentityProviderServiceConfirmDevice(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsCognitoIdentityProviderServiceConfirmDevice, Action<string> otherwise)
    {
        if (this == AwsCognitoIdentityProviderServiceConfirmDevice) onAwsCognitoIdentityProviderServiceConfirmDevice();
        else otherwise(Value);
    }
}
