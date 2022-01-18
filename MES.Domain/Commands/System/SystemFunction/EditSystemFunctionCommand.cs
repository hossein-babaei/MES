using System;

namespace MES.Domain.Commands.System.SystemFunction
{
    public class EditSystemFunctionCommand : SystemFunctionCommand
    {
        public EditSystemFunctionCommand()
        {

        }

        public EditSystemFunctionCommand(long id, string name, string tableName, long? tableId, string code, int predecessor, DateTime createDate, DateTime? lastModifiedDate, string creatorId, long subModuleId, long? systemModelId)
        {
            Id = id;
            Name = name;
            TableName = tableName;
            TableId = tableId;
            Code = code;
            Predecessor = predecessor;
            CreateDate = createDate;
            LastModifiedDate = lastModifiedDate;
            CreatorId = creatorId;
            SubModuleId = subModuleId;
            SystemModelId = systemModelId;
        }
    }
}
