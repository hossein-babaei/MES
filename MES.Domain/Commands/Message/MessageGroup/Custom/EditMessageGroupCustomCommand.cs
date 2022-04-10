using MES.Domain.Core.Commands;
using Microsoft.AspNetCore.Http;

namespace MES.Domain.Commands.Message.MessageGroup.Custom
{
    public class EditMessageGroupCustomCommand : Command
    {
        public string RowId { get; set; }
        public string Title { get; set; }
        public IFormFile Avatar { get; set; }
        public string UploadPath { get; set; }
        public string[] SelectedUserIds { get; set; }
    }
}
