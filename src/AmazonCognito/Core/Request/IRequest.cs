using System.Net.Http;

namespace AmazonCognito.Core.Request;

internal interface IRequest
{
    HttpContent? Get();

    bool CanRetry { get; }
}
