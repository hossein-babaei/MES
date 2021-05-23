using System;

namespace MES.Models
{
    public class SupporterListVM
    {
        public long Id { get; set; }
        public string RowId { get; set; }
        public string UserId { get; set; }
        public string FullName { get; set; }
        public string NickName { get; set; }
        public DateTime ValidFrom { get; set; }
        public DateTime? ValidTo { get; set; }
    }
}
