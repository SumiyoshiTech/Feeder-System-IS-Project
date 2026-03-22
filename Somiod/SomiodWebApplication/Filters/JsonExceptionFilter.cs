using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Net;
using System.Net.Http;
using System.Web.Http.Filters;

namespace SomiodWebApplication.Filters
{
   
        public class JsonExceptionFilter : ExceptionFilterAttribute
        {
            public override void OnException(HttpActionExecutedContext context)
            {
                var response = context.Request.CreateResponse(
                    HttpStatusCode.InternalServerError,
                    new { error = "Internal server error" }
                );
                context.Response = response;
            }
        }
    
}