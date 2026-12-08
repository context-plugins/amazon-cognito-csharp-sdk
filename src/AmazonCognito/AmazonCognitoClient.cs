using System.Net.Http;
using AmazonCognito.Api;
using AmazonCognito.Core;
using AmazonCognito.Core.Configuration;
using AmazonCognito.Core.Logging;
using AmazonCognito.Core.Models;

namespace AmazonCognito;

/// <summary>
/// Generated from AWS's published Smithy model for Amazon Cognito Identity Provider. 23 operation(s).
/// </summary>
public sealed class AmazonCognitoClient
{
    private readonly RawClient _rawClient;
    private readonly Server _server;
    private readonly AuthSchemes _auth;

    public AmazonCognitoClient(HttpClient httpClient, AmazonCognitoClientOptions options)
    {
        _server = new Server(options.Environment, options.Server);
        var queryParameterFactory = new QueryParameterFactory([]);
        var templateParamsFactory = new TemplateParamsFactory([]);
        var urlFactory = new UriFactory(queryParameterFactory, templateParamsFactory);
        var headersFactory = new HeadersFactory([
            new HeaderParam("User-Agent", "AmazonCognitoClient/2016-04-18 CSharp"),
            new HeaderParam("X-APIMatic-Lang", "CSharp"),
            new HeaderParam("X-APIMatic-Package-Version", "2016-04-18"),
            new HeaderParam("X-APIMatic-Gen-Version", "4.0.0"),
            new HeaderParam("X-APIMatic-OS", RuntimeEnvironment.Os),
            new HeaderParam("X-APIMatic-Runtime", RuntimeEnvironment.Runtime),
        ]);
        var retryPolicy = new RetryPolicy(options.Retry, options.TimeProvider);
        var sendTimeout = SendTimeout.Create(options.Timeout, options.TimeProvider);
        var httpLogger = new HttpLogger(
            options.Logging.WithEnvironmentDefaults("AMAZON_COGNITO_LOG"),
            "AmazonCognitoClient",
            options.TimeProvider);
        var responseContexts = new ResponseContextFactory(options.TimeProvider, options.StreamReadTimeout);
        _rawClient =
            new RawClient(
                httpClient,
                urlFactory,
                headersFactory,
                retryPolicy,
                sendTimeout,
                httpLogger,
                options.Hooks,
                responseContexts);
        _auth = new AuthSchemes(options);
    }

    public AmazonCognitoIdentity AmazonCognitoIdentity =>
        field ??= new AmazonCognitoIdentity(_rawClient, _server, _auth);

    public AmazonCognitoIdentityProvider AmazonCognitoIdentityProvider =>
        field ??= new AmazonCognitoIdentityProvider(_rawClient, _server, _auth);

    public Datasets Datasets => field ??= new Datasets(_rawClient, _server, _auth);

    public ManagedLoginBranding ManagedLoginBranding => field ??= new ManagedLoginBranding(_rawClient, _server, _auth);

    public Operations Operations => field ??= new Operations(_rawClient, _server, _auth);

    public Term Term => field ??= new Term(_rawClient, _server, _auth);

    public UserPoolClientSecret UserPoolClientSecret => field ??= new UserPoolClientSecret(_rawClient, _server, _auth);

    public UserPoolReplica UserPoolReplica => field ??= new UserPoolReplica(_rawClient, _server, _auth);
}
