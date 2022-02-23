using MES.Domain.Models;
using Microsoft.AspNetCore.Identity;
using RestSharp;
using System;
using System.Net;
using System.Security.Claims;
using System.Threading.Tasks;

namespace MES.Application.Web.Security
{
    public static class ApiHelper
    {
        public static async Task<string> GetAuthToken(UserManager<ApplicationUser> userManager, ClaimsPrincipal user)
        {
            var userInfo = await userManager.GetUserAsync(user);
            var now = DateTime.Now;
            if ((userInfo.ApiAccessKeyGenerateTime.HasValue && userInfo.ApiAccessKeyGenerateTime.Value.AddMinutes(Convert.ToDouble(Library.Configurations.ConfigurationManager.AppSetting["ApiAccessExpiryTime"])) <= now) || string.IsNullOrEmpty(userInfo.ApiAccessKey))
            {
                userInfo.ApiAccessKey = Guid.NewGuid().ToString();
                userInfo.ApiAccessKeyGenerateTime = now;
                await userManager.UpdateAsync(userInfo);
            }

            var client = new RestClient("https://localhost:44387");

            var request = new RestRequest("api/Authenticate", Method.POST).AddJsonBody(new { userName = userInfo.UserName, apiAccessKey = userInfo.ApiAccessKey });
            var response = await client.ExecuteAsync(request);

            string token = "";

            if (response.IsSuccessful)
            {
                if (response.StatusCode.Equals(HttpStatusCode.NoContent))
                {
                    userInfo.ApiAccessKey = Guid.NewGuid().ToString();
                    userInfo.ApiAccessKeyGenerateTime = now;
                    await userManager.UpdateAsync(userInfo);

                    var req = new RestRequest("api/Authenticate", Method.POST).AddJsonBody(new { userName = userInfo.UserName, apiAccessKey = userInfo.ApiAccessKey });
                    var res = await client.ExecuteAsync(req);

                    if (res.IsSuccessful && res.StatusCode.Equals(HttpStatusCode.OK))
                        token = response.Content.Split(',')[0].Split(':')[1];
                }
                
                if (response.StatusCode.Equals(HttpStatusCode.OK))
                    token = response.Content.Split(',')[0].Split(':')[1];
            }

            return "Bearer " + token.Replace("\"", "");
        } 
    }
}
