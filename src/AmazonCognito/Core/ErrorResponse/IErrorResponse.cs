using System.Threading;
using System.Threading.Tasks;
using AmazonCognito.Core.Models;

namespace AmazonCognito.Core.ErrorResponse;

internal interface IErrorResponse<TError>
{
    Task<TError> Map(ResponseContext context, CancellationToken cancellationToken);
}
