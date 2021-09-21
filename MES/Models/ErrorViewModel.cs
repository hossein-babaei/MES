using System;

namespace MES.Mvc.Models
{
    public class ErrorViewModel
    {
        public string RequestId { get; set; }

        public bool ShowRequestId => !string.IsNullOrEmpty(RequestId);
    }

    public class StatusCodeErrorModel
    {
        public int Code { get; set; }
        public string Message { get; set; }
        public string Description { get; set; }
        public string OriginalPath { get; set; }
        public string OriginalQueryString { get; set; }
    }
}
