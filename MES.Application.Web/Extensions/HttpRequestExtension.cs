using Microsoft.AspNetCore.Http;
using System;

namespace MES.Application.Web.Extensions
{
    public static class HttpRequestExtension
    {
        /// <summary>
        /// Determines whether the specified HTTP request is an AJAX request.
        /// </summary>
        /// 
        /// <returns>
        /// true if the specified HTTP request is an AJAX request; otherwise, false.
        /// </returns>
        /// <param name="request">The HTTP request.</param><exception cref="T:System.ArgumentNullException">The <paramref name="request"/> parameter is null (Nothing in Visual Basic).</exception>
        public static bool IsAjaxRequest(this HttpRequest request)
        {
            if (request == null)
                throw new ArgumentNullException("request");

            if (request.Headers != null)
                return request.Headers["X-Requested-With"].ToString() == "XMLHttpRequest";

            return false;
        }

        public static bool IsStaticContent(this HttpRequest request)
        {
            if (request == null)
                throw new ArgumentNullException("request");

            if (request.Headers != null)
                return request.Headers["content-type"].ToString().Contains("image") || request.Headers["Accept"].ToString().Contains("image");

            return false;
        }
    }
}
