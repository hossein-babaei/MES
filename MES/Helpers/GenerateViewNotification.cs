using MES.Domain;
using MES.Domain.Enums;
using MES.Mvc.Models;
using Microsoft.Extensions.Localization;
using System;
using System.Collections.Generic;

namespace Helpers
{
    public class ViewNotification
    {
        public string Title { get; set; }
        public string Description { get; set; }
        public byte Type { get; set; } //ViewNotificationTypes enum
        public string Url { get; set; }
    }

    public class GenerateViewNotification
    {
        private readonly IStringLocalizer<MessageResource> _localizer;

        public GenerateViewNotification(IStringLocalizer<MessageResource> localizer)
        {
            _localizer = localizer;
        }

        public List<ViewNotification> GlobalSuccess()
        {
            var list = new List<ViewNotification>
            {
                new ViewNotification
                {
                    Title = _localizer["System message"].ToString(),
                    Description = _localizer["The operation was successful."].ToString(),
                    Type = (byte)ViewNotificationTypes.success
                }
            };
            return list;
        }

        public List<ViewNotification> GlobalFormInvalid()
        {
            var list = new List<ViewNotification>
            {
                new ViewNotification
                {
                    Title = _localizer["System message"].ToString(),
                    Description = _localizer["The operation was not successful. Details: Form validation error, please review posted data."].ToString(),
                    Type = (byte)ViewNotificationTypes.error
                }
            };
            return list;
        }

        public List<ViewNotification> GlobalException(Exception e)
        {
            var list = new List<ViewNotification>();

            if (string.IsNullOrEmpty(e.Message))
            {
                list.Add(new ViewNotification
                {
                    Title = _localizer["System message"].ToString(),
                    Description = _localizer["The operation was not successful. Details: exception"].ToString(),
                    Type = (byte)ViewNotificationTypes.error
                });
            }
            else
            {
                list.Add(new ViewNotification
                {
                    Title = _localizer["System message"].ToString(),
                    Description = _localizer["The operation was not successful. Details: {0}", e.Message].ToString(),
                    Type = (byte)ViewNotificationTypes.error
                });
            }

            if (e.InnerException != null)
            {
                list.Add(new ViewNotification
                {
                    Title = _localizer["System message"].ToString(),
                    Description = _localizer["The operation was not successful. Details: {0}", e.InnerException.Message].ToString(),
                    Type = (byte)ViewNotificationTypes.error
                });
            }

            return list;
        }

        public List<ViewNotification> CustomError(string errorMessage)
        {
            var list = new List<ViewNotification>
            {
                new ViewNotification
                {
                    Title = _localizer["System message"].ToString(),
                    Description = errorMessage,
                    Type = (byte)ViewNotificationTypes.error
                }
            };

            return list;
        }

        public List<ViewNotification> CustomErrorList(List<string> errorMessages)
        {
            var list = new List<ViewNotification>();

            foreach (var error in errorMessages)
            {
                list.Add(new ViewNotification
                {
                    Title = _localizer["System message"].ToString(),
                    Description = error,
                    Type = (byte)ViewNotificationTypes.error
                });
            }

            return list;
        }

        public List<ViewNotification> CustomSuccess(string successMessage)
        {
            var list = new List<ViewNotification>
            {
                new ViewNotification
                {
                    Title = _localizer["System message"].ToString(),
                    Description = successMessage,
                    Type = (byte)ViewNotificationTypes.success
                }
            };

            return list;
        }
    }
}
