using System;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Enum;

namespace AmazonCognito.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDescribeUserImportJob>))]
public sealed class XAmzTargetDescribeUserImportJob : OpenStringEnum<XAmzTargetDescribeUserImportJob>
{
    private XAmzTargetDescribeUserImportJob(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDescribeUserImportJob AwsCognitoIdentityProviderServiceDescribeUserImportJob = new(
        "AWSCognitoIdentityProviderService.DescribeUserImportJob");

    public TResult Match<TResult>(Func<TResult> onAwsCognitoIdentityProviderServiceDescribeUserImportJob,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsCognitoIdentityProviderServiceDescribeUserImportJob => onAwsCognitoIdentityProviderServiceDescribeUserImportJob(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsCognitoIdentityProviderServiceDescribeUserImportJob, Action<string> otherwise)
    {
        if (this ==
            AwsCognitoIdentityProviderServiceDescribeUserImportJob) onAwsCognitoIdentityProviderServiceDescribeUserImportJob();
        else otherwise(Value);
    }
}
