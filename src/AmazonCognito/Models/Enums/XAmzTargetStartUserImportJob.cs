using System;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Enum;

namespace AmazonCognito.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetStartUserImportJob>))]
public sealed class XAmzTargetStartUserImportJob : OpenStringEnum<XAmzTargetStartUserImportJob>
{
    private XAmzTargetStartUserImportJob(string value) : base(value)
    {
    }

    public static readonly XAmzTargetStartUserImportJob AwsCognitoIdentityProviderServiceStartUserImportJob = new(
        "AWSCognitoIdentityProviderService.StartUserImportJob");

    public TResult Match<TResult>(Func<TResult> onAwsCognitoIdentityProviderServiceStartUserImportJob,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsCognitoIdentityProviderServiceStartUserImportJob => onAwsCognitoIdentityProviderServiceStartUserImportJob(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsCognitoIdentityProviderServiceStartUserImportJob, Action<string> otherwise)
    {
        if (this ==
            AwsCognitoIdentityProviderServiceStartUserImportJob) onAwsCognitoIdentityProviderServiceStartUserImportJob();
        else otherwise(Value);
    }
}
