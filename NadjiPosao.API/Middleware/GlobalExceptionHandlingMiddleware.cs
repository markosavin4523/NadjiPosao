using FluentValidation;
using NadjiPosao.Application.Exceptions;
using NadjiPosao.Application.Logging;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace NadjiPosao.API.Middleware
{
    public class GlobalExceptionHandlingMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly IExceptionLogger _logger;

        public GlobalExceptionHandlingMiddleware(RequestDelegate next, IExceptionLogger logger)
        {
            _next = next;
            _logger = logger;
        }
        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (System.Exception ex)
            {
                context.Response.ContentType = "application/json";

                if (ex is ValidationException e)
                {
                    context.Response.StatusCode = 422;
                    var errors = e.Errors.Select(x => new
                    {
                        ErrorMessage = x.ErrorMessage,
                        PropertyName = x.PropertyName
                    });

                    await context.Response.WriteAsJsonAsync(errors);
                    return;
                }
                if (ex is EntityNotFoundException)
                {
                    context.Response.StatusCode = 404;
                    return;
                }
                if (ex is ConflictException)
                {
                    context.Response.StatusCode = 409;
                    await context.Response.WriteAsJsonAsync(new
                    {
                        Message = ex.Message
                    });
                    return;
                }

                if (ex is NadjiPosao.Application.Exceptions.UnauthorizedUseCaseException)
                {
                    context.Response.StatusCode = 401;
                   
                    return;
                }

                context.Response.StatusCode = 500;
                Guid id = _logger.Log(ex);

                await context.Response.WriteAsJsonAsync(new
                {
                    message = "An unexpected error has occured. " +
                              $"Please contact support using this parameter: {id}."
                });

                return;
            }
        }

    }
}
