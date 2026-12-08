using System;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Enum;

namespace AmazonCognito.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAdminForgetDevice>))]
public sealed class XAmzTargetAdminForgetDevice : OpenStringEnum<XAmzTargetAdminForgetDevice>
{
    private XAmzTargetAdminForgetDevice(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAdminForgetDevice AwsCognitoIdentityProviderServiceAdminForgetDevice = new(
        "AWSCognitoIdentityProviderService.AdminForgetDevice");

    public TResult Match<TResult>(Func<TResult> onAwsCognitoIdentityProviderServiceAdminForgetDevice,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsCognitoIdentityProviderServiceAdminForgetDevice => onAwsCognitoIdentityProviderServiceAdminForgetDevice(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsCognitoIdentityProviderServiceAdminForgetDevice, Action<string> otherwise)
    {
        if (this ==
            AwsCognitoIdentityProviderServiceAdminForgetDevice) onAwsCognitoIdentityProviderServiceAdminForgetDevice();
        else otherwise(Value);
    }
}
