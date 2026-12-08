using System;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Enum;

namespace AmazonCognito.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetGlobalSignOut>))]
public sealed class XAmzTargetGlobalSignOut : OpenStringEnum<XAmzTargetGlobalSignOut>
{
    private XAmzTargetGlobalSignOut(string value) : base(value)
    {
    }

    public static readonly XAmzTargetGlobalSignOut AwsCognitoIdentityProviderServiceGlobalSignOut = new(
        "AWSCognitoIdentityProviderService.GlobalSignOut");

    public TResult Match<TResult>(Func<TResult> onAwsCognitoIdentityProviderServiceGlobalSignOut,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsCognitoIdentityProviderServiceGlobalSignOut => onAwsCognitoIdentityProviderServiceGlobalSignOut(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsCognitoIdentityProviderServiceGlobalSignOut, Action<string> otherwise)
    {
        if (this == AwsCognitoIdentityProviderServiceGlobalSignOut) onAwsCognitoIdentityProviderServiceGlobalSignOut();
        else otherwise(Value);
    }
}
