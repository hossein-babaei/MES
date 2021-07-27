using MES.Domain.Models;
using Microsoft.AspNetCore.Identity;
using RestSharp;
using System;
using System.Net;
using System.Security.Claims;
using System.Threading.Tasks;

namespace Helpers
{
    public static class ApiHelper
    {
        public static async Task<string> GetAuthToken(UserManager<ApplicationUser> userManager, ClaimsPrincipal user)
        {
            var userInfo = await userManager.GetUserAsync(user);
            var now = DateTime.Now;
            if (userInfo.ApiAccessKeyGenerateTime.HasValue && userInfo.ApiAccessKeyGenerateTime.Value.AddMinutes(Convert.ToDouble(ConfigurationManager.AppSetting["ApiAccessExpiryTime"])) <= now)
            {
                userInfo.ApiAccessKey = Guid.NewGuid().ToString();
                userInfo.ApiAccessKeyGenerateTime = now;
                await userManager.UpdateAsync(userInfo);
            }

            var client = new RestClient("https://localhost:44387");

            var request = new RestRequest("api/Authenticate", Method.POST).AddJsonBody(new { UserName = userInfo.UserName, ApiAccessKey = userInfo.ApiAccessKey });
            var response = await client.ExecuteAsync(request);

            string token = "";

            if (response.IsSuccessful)
            {
                if (response.StatusCode.Equals(HttpStatusCode.NoContent))
                {
                    userInfo.ApiAccessKey = Guid.NewGuid().ToString();
                    userInfo.ApiAccessKeyGenerateTime = now;
                    await userManager.UpdateAsync(userInfo);

                    var req = new RestRequest("api/Authenticate", Method.POST).AddJsonBody(new { UserName = userInfo.UserName, ApiAccessKey = userInfo.ApiAccessKey });
                    var res = await client.ExecuteAsync(req);

                    if (res.IsSuccessful && res.StatusCode.Equals(HttpStatusCode.OK))
                        token = res.Headers[0].ToString();
                }

                if (response.StatusCode.Equals(HttpStatusCode.OK))
                    token = response.Headers[0].ToString();
            }

            return token;
        } 
    }
}
