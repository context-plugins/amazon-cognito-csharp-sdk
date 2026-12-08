using System;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Enum;

namespace AmazonCognito.Models.Enums;

/// <summary>
/// The type of encryption key used for the user pool. AWS_OWNED_KEY A key owned by Amazon Web Services in Key Management Service. CUSTOMER_MANAGED_KEY A key managed by the customer in Key Management Service. You must use a multi-region key to enable multi-region replication for a user pool.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<KeyType>))]
public sealed class KeyType : OpenStringEnum<KeyType>
{
    private KeyType(string value) : base(value)
    {
    }

    public static readonly KeyType AwsOwnedKey = new("AWS_OWNED_KEY");

    public static readonly KeyType CustomerManagedKey = new("CUSTOMER_MANAGED_KEY");

    public TResult Match<TResult>(Func<TResult> onAwsOwnedKey,
        Func<TResult> onCustomerManagedKey,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AwsOwnedKey => onAwsOwnedKey(),
            _ when this == CustomerManagedKey => onCustomerManagedKey(),
            _ => otherwise(Value)
        };

    public void Match(Action onAwsOwnedKey, Action onCustomerManagedKey, Action<string> otherwise)
    {
        if (this == AwsOwnedKey) onAwsOwnedKey();
        else if (this == CustomerManagedKey) onCustomerManagedKey();
        else otherwise(Value);
    }
}
