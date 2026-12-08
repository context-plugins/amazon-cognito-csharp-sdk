using AmazonCognito.Core.Models;
using AmazonCognito.Servers;

namespace AmazonCognito;

public class Server
{
    private readonly ServerEnvironment _environment;
    private readonly ServerOptions _options;

    internal Server(ServerEnvironment environment, ServerOptions options)
    {
        _environment = environment;
        _options = options;
    }

    internal UrlTemplate Default(string path) => _options.Default.Resolve(_environment, path);
    internal UrlTemplate Secondary(string path) => _options.Secondary.Resolve(_environment, path);
    internal UrlTemplate DefaultAmazonCognitoIdentityProviderDatasetsApi(string path) =>
        _options.DefaultAmazonCognitoIdentityProviderDatasetsApi.Resolve(_environment, path);
}
