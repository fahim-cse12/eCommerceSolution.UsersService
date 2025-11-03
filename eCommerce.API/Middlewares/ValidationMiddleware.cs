using FluentValidation;
using FluentValidation.Results;
using System.Text.Json;

namespace eCommerce.API.Middlewares
{
    public class ValidationMiddleware
    {
        private readonly RequestDelegate _next;

        public ValidationMiddleware(RequestDelegate next)
        {
            _next = next;
        }

        public async Task InvokeAsync(HttpContext context, IServiceProvider serviceProvider)
        {
            if (context.Request.ContentType?.Contains("application/json") == true &&
                (context.Request.Method == HttpMethods.Post ||
                 context.Request.Method == HttpMethods.Put ||
                 context.Request.Method == HttpMethods.Patch))
            {
                context.Request.EnableBuffering(); // allow multiple reads

                // ✅ DO NOT use 'using' here — it disposes the stream
                var reader = new StreamReader(context.Request.Body);
                var body = await reader.ReadToEndAsync();
                context.Request.Body.Position = 0; // reset stream for the next middleware

                if (!string.IsNullOrWhiteSpace(body))
                {
                    try
                    {
                        var endpoint = context.GetEndpoint();
                        var descriptor = endpoint?.Metadata
                            .OfType<Microsoft.AspNetCore.Mvc.Abstractions.ActionDescriptor>()
                            .FirstOrDefault();

                        var modelType = descriptor?.Parameters?
                            .FirstOrDefault(p => p.ParameterType.IsClass)?.ParameterType;

                        if (modelType != null)
                        {
                            var model = JsonSerializer.Deserialize(body, modelType, new JsonSerializerOptions
                            {
                                PropertyNameCaseInsensitive = true
                            });

                            var validatorType = typeof(IValidator<>).MakeGenericType(modelType);
                            var validator = serviceProvider.GetService(validatorType);

                            if (validator != null)
                            {
                                var method = validatorType.GetMethod("ValidateAsync", new[] { modelType, typeof(CancellationToken) });
                                var task = (Task<ValidationResult>)method!.Invoke(validator, new object[] { model!, CancellationToken.None })!;
                                var result = await task;

                                if (!result.IsValid)
                                {
                                    context.Response.StatusCode = StatusCodes.Status400BadRequest;
                                    context.Response.ContentType = "application/json";

                                    var errors = result.Errors.Select(e => new
                                    {
                                        e.PropertyName,
                                        e.ErrorMessage
                                    });

                                    await context.Response.WriteAsync(JsonSerializer.Serialize(new { Errors = errors }));
                                    return;
                                }
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        // Log but don't break the pipeline
                        Console.WriteLine($"Validation Middleware error: {ex.Message}");
                    }
                }
            }

            await _next(context);
        }
    }
}
