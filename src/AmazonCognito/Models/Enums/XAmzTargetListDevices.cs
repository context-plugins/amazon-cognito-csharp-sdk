using System;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Enum;

namespace AmazonCognito.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListDevices>))]
public sealed class XAmzTargetListDevices : OpenStringEnum<XAmzTargetListDevices>
{
    private XAmzTargetListDevices(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListDevices AwsCognitoIdentityProviderServiceListDevices = new(
        "AWSCognitoIdentityProviderService.ListDevices");

    public TResult Match<TResult>(Func<TResult> onAwsCognitoIdentityProviderServiceListDevices,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsCognitoIdentityProviderServiceListDevices => onAwsCognitoIdentityProviderServiceListDevices(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsCognitoIdentityProviderServiceListDevices, Action<string> otherwise)
    {
        if (this == AwsCognitoIdentityProviderServiceListDevices) onAwsCognitoIdentityProviderServiceListDevices();
        else otherwise(Value);
    }
}
