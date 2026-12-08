using System;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Enum;

namespace AmazonCognito.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListUserImportJobs>))]
public sealed class XAmzTargetListUserImportJobs : OpenStringEnum<XAmzTargetListUserImportJobs>
{
    private XAmzTargetListUserImportJobs(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListUserImportJobs AwsCognitoIdentityProviderServiceListUserImportJobs = new(
        "AWSCognitoIdentityProviderService.ListUserImportJobs");

    public TResult Match<TResult>(Func<TResult> onAwsCognitoIdentityProviderServiceListUserImportJobs,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsCognitoIdentityProviderServiceListUserImportJobs => onAwsCognitoIdentityProviderServiceListUserImportJobs(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsCognitoIdentityProviderServiceListUserImportJobs, Action<string> otherwise)
    {
        if (this ==
            AwsCognitoIdentityProviderServiceListUserImportJobs) onAwsCognitoIdentityProviderServiceListUserImportJobs();
        else otherwise(Value);
    }
}
