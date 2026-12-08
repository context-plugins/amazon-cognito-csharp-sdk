using System;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Enum;

namespace AmazonCognito.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAssociateSoftwareToken>))]
public sealed class XAmzTargetAssociateSoftwareToken : OpenStringEnum<XAmzTargetAssociateSoftwareToken>
{
    private XAmzTargetAssociateSoftwareToken(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAssociateSoftwareToken AwsCognitoIdentityProviderServiceAssociateSoftwareToken = new(
        "AWSCognitoIdentityProviderService.AssociateSoftwareToken");

    public TResult Match<TResult>(Func<TResult> onAwsCognitoIdentityProviderServiceAssociateSoftwareToken,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                AwsCognitoIdentityProviderServiceAssociateSoftwareToken => onAwsCognitoIdentityProviderServiceAssociateSoftwareToken(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsCognitoIdentityProviderServiceAssociateSoftwareToken, Action<string> otherwise)
    {
        if (this ==
            AwsCognitoIdentityProviderServiceAssociateSoftwareToken) onAwsCognitoIdentityProviderServiceAssociateSoftwareToken();
        else otherwise(Value);
    }
}
