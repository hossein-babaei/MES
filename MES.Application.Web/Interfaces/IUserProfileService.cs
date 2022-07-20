using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MES.Application.Web.Interfaces
{
    public interface IUserProfileService
    {
        public string GetUserId();
        public string GetUserName();
        public Task<string> GetUserPhoneNumber();
    }
}
