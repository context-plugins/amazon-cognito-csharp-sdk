using System;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Enum;

namespace AmazonCognito.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetUpdateDeviceStatus>))]
public sealed class XAmzTargetUpdateDeviceStatus : OpenStringEnum<XAmzTargetUpdateDeviceStatus>
{
    private XAmzTargetUpdateDeviceStatus(string value) : base(value)
    {
    }

    public static readonly XAmzTargetUpdateDeviceStatus AwsCognitoIdentityProviderServiceUpdateDeviceStatus = new(
        "AWSCognitoIdentityProviderService.UpdateDeviceStatus");

    public TResult Match<TResult>(Func<TResult> onAwsCognitoIdentityProviderServiceUpdateDeviceStatus,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsCognitoIdentityProviderServiceUpdateDeviceStatus => onAwsCognitoIdentityProviderServiceUpdateDeviceStatus(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsCognitoIdentityProviderServiceUpdateDeviceStatus, Action<string> otherwise)
    {
        if (this ==
            AwsCognitoIdentityProviderServiceUpdateDeviceStatus) onAwsCognitoIdentityProviderServiceUpdateDeviceStatus();
        else otherwise(Value);
    }
}
