using System;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Enum;

namespace AmazonCognito.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAdminListDevices>))]
public sealed class XAmzTargetAdminListDevices : OpenStringEnum<XAmzTargetAdminListDevices>
{
    private XAmzTargetAdminListDevices(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAdminListDevices AwsCognitoIdentityProviderServiceAdminListDevices = new(
        "AWSCognitoIdentityProviderService.AdminListDevices");

    public TResult Match<TResult>(Func<TResult> onAwsCognitoIdentityProviderServiceAdminListDevices,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsCognitoIdentityProviderServiceAdminListDevices => onAwsCognitoIdentityProviderServiceAdminListDevices(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsCognitoIdentityProviderServiceAdminListDevices, Action<string> otherwise)
    {
        if (this ==
            AwsCognitoIdentityProviderServiceAdminListDevices) onAwsCognitoIdentityProviderServiceAdminListDevices();
        else otherwise(Value);
    }
}
