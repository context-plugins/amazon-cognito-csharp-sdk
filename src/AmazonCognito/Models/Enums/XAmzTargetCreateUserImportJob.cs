using System;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Enum;

namespace AmazonCognito.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetCreateUserImportJob>))]
public sealed class XAmzTargetCreateUserImportJob : OpenStringEnum<XAmzTargetCreateUserImportJob>
{
    private XAmzTargetCreateUserImportJob(string value) : base(value)
    {
    }

    public static readonly XAmzTargetCreateUserImportJob AwsCognitoIdentityProviderServiceCreateUserImportJob = new(
        "AWSCognitoIdentityProviderService.CreateUserImportJob");

    public TResult Match<TResult>(Func<TResult> onAwsCognitoIdentityProviderServiceCreateUserImportJob,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsCognitoIdentityProviderServiceCreateUserImportJob => onAwsCognitoIdentityProviderServiceCreateUserImportJob(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsCognitoIdentityProviderServiceCreateUserImportJob, Action<string> otherwise)
    {
        if (this ==
            AwsCognitoIdentityProviderServiceCreateUserImportJob) onAwsCognitoIdentityProviderServiceCreateUserImportJob();
        else otherwise(Value);
    }
}
