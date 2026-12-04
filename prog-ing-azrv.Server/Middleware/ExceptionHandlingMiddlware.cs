using prog_ing_azrv.Server.Exceptions;
using System.ComponentModel.DataAnnotations;
using System.Net;
using System.Text.Json;

namespace prog_ing_azrv.Server.Middleware
{
    public class ExceptionHandlingMiddlware
    {
        private readonly RequestDelegate next;
        public ExceptionHandlingMiddlware(RequestDelegate next)
        {
            this.next = next;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await next(context);
            }
            catch(Exception ex)
            {
                await HandleExceptionAsync(context, ex);
            }
        }

        private async Task HandleExceptionAsync(HttpContext context, Exception ex)
        {
            var response = context.Response;
            response.ContentType="application/json";

            var (statusCode, message) = ex switch
            {
                NoSuchInstanceException => (HttpStatusCode.NotFound, ex.Message),
                _=>(HttpStatusCode.BadRequest, ex.Message)
            };

            response.StatusCode = (int)statusCode;
           
            var result = JsonSerializer.Serialize(
                new
                {
                    error = message,
                    statusCode = statusCode,
                });

            await response.WriteAsync(result);
            }
        }
    }
