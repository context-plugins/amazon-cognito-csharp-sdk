using System;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Enum;

namespace AmazonCognito.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetForgetDevice>))]
public sealed class XAmzTargetForgetDevice : OpenStringEnum<XAmzTargetForgetDevice>
{
    private XAmzTargetForgetDevice(string value) : base(value)
    {
    }

    public static readonly XAmzTargetForgetDevice AwsCognitoIdentityProviderServiceForgetDevice = new(
        "AWSCognitoIdentityProviderService.ForgetDevice");

    public TResult Match<TResult>(Func<TResult> onAwsCognitoIdentityProviderServiceForgetDevice,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsCognitoIdentityProviderServiceForgetDevice => onAwsCognitoIdentityProviderServiceForgetDevice(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsCognitoIdentityProviderServiceForgetDevice, Action<string> otherwise)
    {
        if (this == AwsCognitoIdentityProviderServiceForgetDevice) onAwsCognitoIdentityProviderServiceForgetDevice();
        else otherwise(Value);
    }
}
