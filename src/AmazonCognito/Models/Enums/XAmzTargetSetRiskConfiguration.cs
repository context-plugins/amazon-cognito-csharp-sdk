using System;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Enum;

namespace AmazonCognito.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetSetRiskConfiguration>))]
public sealed class XAmzTargetSetRiskConfiguration : OpenStringEnum<XAmzTargetSetRiskConfiguration>
{
    private XAmzTargetSetRiskConfiguration(string value) : base(value)
    {
    }

    public static readonly XAmzTargetSetRiskConfiguration AwsCognitoIdentityProviderServiceSetRiskConfiguration = new(
        "AWSCognitoIdentityProviderService.SetRiskConfiguration");

    public TResult Match<TResult>(Func<TResult> onAwsCognitoIdentityProviderServiceSetRiskConfiguration,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsCognitoIdentityProviderServiceSetRiskConfiguration => onAwsCognitoIdentityProviderServiceSetRiskConfiguration(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsCognitoIdentityProviderServiceSetRiskConfiguration, Action<string> otherwise)
    {
        if (this ==
            AwsCognitoIdentityProviderServiceSetRiskConfiguration) onAwsCognitoIdentityProviderServiceSetRiskConfiguration();
        else otherwise(Value);
    }
}
