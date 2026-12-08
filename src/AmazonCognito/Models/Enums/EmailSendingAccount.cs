using System;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Enum;

namespace AmazonCognito.Models.Enums;

/// <summary>
/// Specifies whether Amazon Cognito uses its built-in functionality to send your users email messages, or uses your Amazon Simple Email Service email configuration. Specify one of the following values: COGNITO_DEFAULT When Amazon Cognito emails your users, it uses its built-in email functionality. When you use the default option, Amazon Cognito allows only a limited number of emails each day for your user pool. For typical production environments, the default email limit is less than the required delivery volume. To achieve a higher delivery volume, specify DEVELOPER to use your Amazon SES email
/// </summary>
[JsonConverter(typeof(StringEnumConverter<EmailSendingAccount>))]
public sealed class EmailSendingAccount : OpenStringEnum<EmailSendingAccount>
{
    private EmailSendingAccount(string value) : base(value)
    {
    }

    public static readonly EmailSendingAccount CognitoDefault = new("COGNITO_DEFAULT");

    public static readonly EmailSendingAccount Developer = new("DEVELOPER");

    public TResult Match<TResult>(Func<TResult> onCognitoDefault,
        Func<TResult> onDeveloper,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == CognitoDefault => onCognitoDefault(),
            _ when this == Developer => onDeveloper(),
            _ => otherwise(Value)
        };

    public void Match(Action onCognitoDefault, Action onDeveloper, Action<string> otherwise)
    {
        if (this == CognitoDefault) onCognitoDefault();
        else if (this == Developer) onDeveloper();
        else otherwise(Value);
    }
}
