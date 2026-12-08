using System;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Enum;

namespace AmazonCognito.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetStopUserImportJob>))]
public sealed class XAmzTargetStopUserImportJob : OpenStringEnum<XAmzTargetStopUserImportJob>
{
    private XAmzTargetStopUserImportJob(string value) : base(value)
    {
    }

    public static readonly XAmzTargetStopUserImportJob AwsCognitoIdentityProviderServiceStopUserImportJob = new(
        "AWSCognitoIdentityProviderService.StopUserImportJob");

    public TResult Match<TResult>(Func<TResult> onAwsCognitoIdentityProviderServiceStopUserImportJob,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsCognitoIdentityProviderServiceStopUserImportJob => onAwsCognitoIdentityProviderServiceStopUserImportJob(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsCognitoIdentityProviderServiceStopUserImportJob, Action<string> otherwise)
    {
        if (this ==
            AwsCognitoIdentityProviderServiceStopUserImportJob) onAwsCognitoIdentityProviderServiceStopUserImportJob();
        else otherwise(Value);
    }
}
