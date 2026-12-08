using System;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Enum;

namespace AmazonCognito.Models.Enums;

/// <summary>
/// The password hashing algorithm used to generate the hashes in the CSV file for this import job. Valid values: BCRYPT | SCRYPT | ARGON2ID | PBKDF2_SHA256
/// </summary>
[JsonConverter(typeof(StringEnumConverter<PasswordHashingAlgorithm>))]
public sealed class PasswordHashingAlgorithm : OpenStringEnum<PasswordHashingAlgorithm>
{
    private PasswordHashingAlgorithm(string value) : base(value)
    {
    }

    public static readonly PasswordHashingAlgorithm Bcrypt = new("BCRYPT");

    public static readonly PasswordHashingAlgorithm Scrypt = new("SCRYPT");

    public static readonly PasswordHashingAlgorithm Argon2Id = new("ARGON2ID");

    public static readonly PasswordHashingAlgorithm Pbkdf2Sha256 = new("PBKDF2_SHA256");

    public TResult Match<TResult>(Func<TResult> onBcrypt,
        Func<TResult> onScrypt,
        Func<TResult> onArgon2Id,
        Func<TResult> onPbkdf2Sha256,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Bcrypt => onBcrypt(),
            _ when this == Scrypt => onScrypt(),
            _ when this == Argon2Id => onArgon2Id(),
            _ when this == Pbkdf2Sha256 => onPbkdf2Sha256(),
            _ => otherwise(Value)
        };

    public void Match(Action onBcrypt,
        Action onScrypt,
        Action onArgon2Id,
        Action onPbkdf2Sha256,
        Action<string> otherwise)
    {
        if (this == Bcrypt) onBcrypt();
        else if (this == Scrypt) onScrypt();
        else if (this == Argon2Id) onArgon2Id();
        else if (this == Pbkdf2Sha256) onPbkdf2Sha256();
        else otherwise(Value);
    }
}
