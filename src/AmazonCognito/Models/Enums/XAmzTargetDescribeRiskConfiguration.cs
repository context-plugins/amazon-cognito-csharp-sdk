using System;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Enum;

namespace AmazonCognito.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeRiskConfiguration>))]
public sealed class XAmzTargetDescribeRiskConfiguration : OpenStringEnum<XAmzTargetDescribeRiskConfiguration>
{
    private XAmzTargetDescribeRiskConfiguration(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeRiskConfiguration AwsCognitoIdentityProviderServiceDescribeRiskConfiguration = new(
        "AWSCognitoIdentityProviderService.DescribeRiskConfiguration");

    public TResult Match<TResult>(Func<TResult> onAwsCognitoIdentityProviderServiceDescribeRiskConfiguration,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsCognitoIdentityProviderServiceDescribeRiskConfiguration => onAwsCognitoIdentityProviderServiceDescribeRiskConfiguration(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsCognitoIdentityProviderServiceDescribeRiskConfiguration, Action<string> otherwise)
    {
        if (this ==
            AwsCognitoIdentityProviderServiceDescribeRiskConfiguration) onAwsCognitoIdentityProviderServiceDescribeRiskConfiguration();
        else otherwise(Value);
    }
}
