using System;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using System.Web.Http.Controllers;
using App.Data;
using App.Service.PR;  

namespace PIS.WebAPI.Authentication  
{
    public class Office365AuthorizeAttribute : AuthorizeAttribute
    {
        protected override bool IsAuthorized(HttpActionContext actionContext)
        {
            try
            {
                var headers = actionContext.Request.Headers;
                var token = headers.Authorization?.Parameter;
                var authHeader = headers.Authorization;


                if (authHeader == null || authHeader.Scheme != "Bearer")
                {
                    SetUnauthorizedResponse(actionContext, "Authorization header must include 'Bearer' scheme");
                    return false;
                }

                if (string.IsNullOrEmpty(token))
                {
                    SetUnauthorizedResponse(actionContext, "Token not found");
                    return false;
                }

                string email;
                if (Office365TokenValidator.ValidateToken(token, out email))
                {
                    actionContext.Request.Properties["UserEmail"] = email;
                    actionContext.Request.Properties["AccessToken"] = token;
                    return true;
                }

                SetUnauthorizedResponse(actionContext, "Invalid token");
                return false;
            }
            catch (Exception ex)
            {
                SetUnauthorizedResponse(actionContext, "Error validating token: " + ex.Message);
                return false;
            }
        }

        private void SetUnauthorizedResponse(HttpActionContext actionContext, string message)
        {
            var response = new GeneralResponsesHelperAPI
            {
                Code = 401,
                Reason = message,
                DataAPI = null
            };

            actionContext.Response = actionContext.Request.CreateResponse(
                HttpStatusCode.Unauthorized,
                response,
                actionContext.ControllerContext.Configuration.Formatters.JsonFormatter
            );
        }

        protected override void HandleUnauthorizedRequest(HttpActionContext actionContext)
        {
            if (actionContext.Response == null)
            {
                SetUnauthorizedResponse(actionContext, "Unauthorized access");
            }
        }
    }
}