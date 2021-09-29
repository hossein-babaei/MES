using MES.Application.Library.Enums;
using MES.Domain.Core.Commands;
using System;

namespace MES.Domain.Commands.System.SystemTranslate
{
    public class SystemTranslateCommand : Command
    {
        public long Id { get; set; }
        public string Key { get; protected set; }
        public string Value { get; protected set; }
        public SystemTranslateTypes Type { get; protected set; }
        public SystemTranslateSystemTypes? SystemType { get; protected set; }
        public DateTime CreateDateTime { get; protected set; }
        public DateTime LastModifiedDateTime { get; protected set; }
        public long LanguageId { get; protected set; }
    }
}
