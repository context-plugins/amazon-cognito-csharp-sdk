using System;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Enum;

namespace AmazonCognito.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAdminGetUserAuthFactors>))]
public sealed class XAmzTargetAdminGetUserAuthFactors : OpenStringEnum<XAmzTargetAdminGetUserAuthFactors>
{
    private XAmzTargetAdminGetUserAuthFactors(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAdminGetUserAuthFactors AwsCognitoIdentityProviderServiceAdminGetUserAuthFactors = new(
        "AWSCognitoIdentityProviderService.AdminGetUserAuthFactors");

    public TResult Match<TResult>(Func<TResult> onAwsCognitoIdentityProviderServiceAdminGetUserAuthFactors,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsCognitoIdentityProviderServiceAdminGetUserAuthFactors => onAwsCognitoIdentityProviderServiceAdminGetUserAuthFactors(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsCognitoIdentityProviderServiceAdminGetUserAuthFactors, Action<string> otherwise)
    {
        if (this ==
            AwsCognitoIdentityProviderServiceAdminGetUserAuthFactors) onAwsCognitoIdentityProviderServiceAdminGetUserAuthFactors();
        else otherwise(Value);
    }
}
