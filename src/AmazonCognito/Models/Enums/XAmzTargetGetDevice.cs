using System;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Enum;

namespace AmazonCognito.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetGetDevice>))]
public sealed class XAmzTargetGetDevice : OpenStringEnum<XAmzTargetGetDevice>
{
    private XAmzTargetGetDevice(string value) : base(value)
    {
    }

    public static readonly XAmzTargetGetDevice AwsCognitoIdentityProviderServiceGetDevice = new(
        "AWSCognitoIdentityProviderService.GetDevice");

    public TResult Match<TResult>(Func<TResult> onAwsCognitoIdentityProviderServiceGetDevice,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AwsCognitoIdentityProviderServiceGetDevice => onAwsCognitoIdentityProviderServiceGetDevice(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsCognitoIdentityProviderServiceGetDevice, Action<string> otherwise)
    {
        if (this == AwsCognitoIdentityProviderServiceGetDevice) onAwsCognitoIdentityProviderServiceGetDevice();
        else otherwise(Value);
    }
}
