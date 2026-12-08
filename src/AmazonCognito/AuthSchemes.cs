using AmazonCognito.Core;
using AmazonCognito.Core.Authentication;
using AmazonCognito.Core.Authentication.ApiKey;

namespace AmazonCognito;

internal sealed class AuthSchemes
{
    public IAuthScheme Sigv4 { get; }
    public IAuthScheme Sigv4CognitoIdp { get; }

    public AuthSchemes(AmazonCognitoClientOptions options)
    {
        Sigv4 =
            ApiKeyHeaderScheme.Create(
                "Sigv4",
                "Authorization",
                options.Sigv4Provider,
                options.Sigv4 ?? EnvironmentVariables.Get("AMAZON_COGNITO_SIGV4"));
        Sigv4CognitoIdp =
            ApiKeyHeaderScheme.Create(
                "Sigv4CognitoIdp",
                "Authorization",
                options.Sigv4CognitoIdpProvider,
                options.Sigv4CognitoIdp ?? EnvironmentVariables.Get("AMAZON_COGNITO_SIGV4_COGNITO_IDP"));
    }
}
