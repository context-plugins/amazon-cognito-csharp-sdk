using System;
using System.Text.Json.Serialization;
using AmazonCognito.Core.Models;

namespace AmazonCognito.Models;

public record CustomEmailLambdaVersionConfigType
{
    /// <summary>
    /// The user pool trigger version of the request that Amazon Cognito sends to your Lambda function. Higher-numbered versions add fields that support new features. You must use a LambdaVersion of V1_0 with a custom sender function.
    /// </summary>
    [JsonPropertyName("LambdaVersion")]
    public string LambdaVersion { get; } = "V1_0";

    /// <summary>
    /// The Amazon Resource Name (ARN) of the function that you want to assign to your Lambda trigger.
    /// </summary>
    [JsonPropertyName("LambdaArn")]
    public required string LambdaArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
