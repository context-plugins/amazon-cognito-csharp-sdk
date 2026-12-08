using System;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Enum;

namespace AmazonCognito.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetGetCsvHeader>))]
public sealed class XAmzTargetGetCsvHeader : OpenStringEnum<XAmzTargetGetCsvHeader>
{
    private XAmzTargetGetCsvHeader(string value) : base(value)
    {
    }

    public static readonly XAmzTargetGetCsvHeader AwsCognitoIdentityProviderServiceGetCsvHeader = new(
        "AWSCognitoIdentityProviderService.GetCSVHeader");

    public TResult Match<TResult>(Func<TResult> onAwsCognitoIdentityProviderServiceGetCsvHeader,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsCognitoIdentityProviderServiceGetCsvHeader => onAwsCognitoIdentityProviderServiceGetCsvHeader(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsCognitoIdentityProviderServiceGetCsvHeader, Action<string> otherwise)
    {
        if (this == AwsCognitoIdentityProviderServiceGetCsvHeader) onAwsCognitoIdentityProviderServiceGetCsvHeader();
        else otherwise(Value);
    }
}
