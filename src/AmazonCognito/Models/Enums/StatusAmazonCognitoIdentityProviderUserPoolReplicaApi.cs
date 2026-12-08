using System;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Enum;

namespace AmazonCognito.Models.Enums;

/// <summary>
/// The current status of the replica. CREATING The replica is being created. INACTIVE The replica has been created, but is not accepting requests for end-users. Administrator configuration operations are supported. ACTIVE The replica is available for both end-user and administrator operations. DELETING The replica is being deleted.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusAmazonCognitoIdentityProviderUserPoolReplicaApi>))]
public sealed class StatusAmazonCognitoIdentityProviderUserPoolReplicaApi : OpenStringEnum<StatusAmazonCognitoIdentityProviderUserPoolReplicaApi>
{
    private StatusAmazonCognitoIdentityProviderUserPoolReplicaApi(string value) : base(value)
    {
    }

    public static readonly StatusAmazonCognitoIdentityProviderUserPoolReplicaApi Creating = new("CREATING");

    public static readonly StatusAmazonCognitoIdentityProviderUserPoolReplicaApi Active = new("ACTIVE");

    public static readonly StatusAmazonCognitoIdentityProviderUserPoolReplicaApi Inactive = new("INACTIVE");

    public static readonly StatusAmazonCognitoIdentityProviderUserPoolReplicaApi Deleting = new("DELETING");

    public TResult Match<TResult>(Func<TResult> onCreating,
        Func<TResult> onActive,
        Func<TResult> onInactive,
        Func<TResult> onDeleting,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Creating => onCreating(),
            _ when this == Active => onActive(),
            _ when this == Inactive => onInactive(),
            _ when this == Deleting => onDeleting(),
            _ => otherwise(Value)
        };

    public void Match(Action onCreating,
        Action onActive,
        Action onInactive,
        Action onDeleting,
        Action<string> otherwise)
    {
        if (this == Creating) onCreating();
        else if (this == Active) onActive();
        else if (this == Inactive) onInactive();
        else if (this == Deleting) onDeleting();
        else otherwise(Value);
    }
}
