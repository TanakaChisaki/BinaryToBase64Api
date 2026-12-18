using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Azure.Functions.Worker;

namespace BinaryToBase64Api;

public sealed class BinaryToBase64Function
{
    [Function("BinaryToBase64")]
    public async Task<IActionResult> Run(
        [HttpTrigger(AuthorizationLevel.Function, "post", Route = "binary-to-base64")] HttpRequest request,
        CancellationToken cancellationToken)
    {
        using var buffer = new MemoryStream();
        await request.Body.CopyToAsync(buffer, cancellationToken);

        var base64 = Convert.ToBase64String(buffer.ToArray());
        return new OkObjectResult(new { base64 });
    }
}
