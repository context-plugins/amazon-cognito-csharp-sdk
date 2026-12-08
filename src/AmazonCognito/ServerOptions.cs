using AmazonCognito.Servers;

namespace AmazonCognito;

public class ServerOptions
{
    public DefaultOptions Default { get; set; } = new();
    public SecondaryOptions Secondary { get; set; } = new();
    public DefaultAmazonCognitoIdentityProviderDatasetsApiOptions DefaultAmazonCognitoIdentityProviderDatasetsApi { get; set; } = new();
}
