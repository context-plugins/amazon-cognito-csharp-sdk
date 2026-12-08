using System;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Enum;

namespace AmazonCognito.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAdminGetDevice>))]
public sealed class XAmzTargetAdminGetDevice : OpenStringEnum<XAmzTargetAdminGetDevice>
{
    private XAmzTargetAdminGetDevice(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAdminGetDevice AwsCognitoIdentityProviderServiceAdminGetDevice = new(
        "AWSCognitoIdentityProviderService.AdminGetDevice");

    public TResult Match<TResult>(Func<TResult> onAwsCognitoIdentityProviderServiceAdminGetDevice,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsCognitoIdentityProviderServiceAdminGetDevice => onAwsCognitoIdentityProviderServiceAdminGetDevice(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsCognitoIdentityProviderServiceAdminGetDevice, Action<string> otherwise)
    {
        if (this ==
            AwsCognitoIdentityProviderServiceAdminGetDevice) onAwsCognitoIdentityProviderServiceAdminGetDevice();
        else otherwise(Value);
    }
}
