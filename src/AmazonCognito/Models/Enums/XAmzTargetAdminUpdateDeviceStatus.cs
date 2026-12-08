using System;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Enum;

namespace AmazonCognito.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAdminUpdateDeviceStatus>))]
public sealed class XAmzTargetAdminUpdateDeviceStatus : OpenStringEnum<XAmzTargetAdminUpdateDeviceStatus>
{
    private XAmzTargetAdminUpdateDeviceStatus(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAdminUpdateDeviceStatus AwsCognitoIdentityProviderServiceAdminUpdateDeviceStatus = new(
        "AWSCognitoIdentityProviderService.AdminUpdateDeviceStatus");

    public TResult Match<TResult>(Func<TResult> onAwsCognitoIdentityProviderServiceAdminUpdateDeviceStatus,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsCognitoIdentityProviderServiceAdminUpdateDeviceStatus => onAwsCognitoIdentityProviderServiceAdminUpdateDeviceStatus(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsCognitoIdentityProviderServiceAdminUpdateDeviceStatus, Action<string> otherwise)
    {
        if (this ==
            AwsCognitoIdentityProviderServiceAdminUpdateDeviceStatus) onAwsCognitoIdentityProviderServiceAdminUpdateDeviceStatus();
        else otherwise(Value);
    }
}
