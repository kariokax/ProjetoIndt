using PropostaService.Application.Common;

namespace PropostaService.Api;

internal static class HttpResultsExtensions
{
    public static IResult ToHttpResult<T>(this Result<T> result, Func<T, IResult>? onSuccess = null)
    {
        if (result.IsSuccess && result.Value is not null)
        {
            return onSuccess?.Invoke(result.Value) ?? Results.Ok(result.Value);
        }

        return result.Status switch
        {
            ResultStatus.NotFound => Results.Problem(result.Error, statusCode: StatusCodes.Status404NotFound),
            ResultStatus.Invalid => Results.Problem(result.Error, statusCode: StatusCodes.Status400BadRequest),
            _ => Results.Problem(result.Error ?? "Erro inesperado.", statusCode: StatusCodes.Status400BadRequest)
        };
    }

    public static IResult ToHttpResult(this Result result)
    {
        if (result.IsSuccess)
        {
            return Results.Ok();
        }

        return result.Status switch
        {
            ResultStatus.NotFound => Results.Problem(result.Error, statusCode: StatusCodes.Status404NotFound),
            ResultStatus.Invalid => Results.Problem(result.Error, statusCode: StatusCodes.Status400BadRequest),
            _ => Results.Problem(result.Error ?? "Erro inesperado.", statusCode: StatusCodes.Status400BadRequest)
        };
    }
}
