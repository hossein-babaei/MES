namespace MES.Application.Library.Constants
{
    public class SystemLogEvents
    {
        //debug
        public const int GenerateItems = 1000;

        
        //information
        public const int ListItems = 1001;
        public const int GetItem = 1002;
        public const int AddItem = 1003;
        public const int UpdateItem = 1004;
        public const int DeleteItem = 1005;

        public const int ActionExecuting = 1100;
        public const int ActionExecuted = 1101;

        //fatal
        public const int TestItem = 3000;


        //fatal
        public const int GetItemNotFound = 4000;
        public const int UpdateItemNotFound = 4001;
        public const int DeleteItemNotFound = 4002;

        //error
        public const int DatabaseException = 5000;
    }
}
