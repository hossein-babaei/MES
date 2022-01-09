namespace MES.Domain.Views
{
    public class SystemSecurityRoutesView
    {
        public int Id { get; set; }
        public string ActionName { get; set; }
        public string ControllerName { get; set; }
        public string Path { get; set; }
        public string DisplayName { get; set; }
        public string FunctionName { get; set; }
        public string TranslateValue { get; set; }
        public long LanguageId { get; set; }
    }

//    @"
//                                Create View  SystemSecurityRoutesView
//As
//Select ActionName, ControllerName, CONCAT('/',ControllerName,'/',ActionName) As [Path], DisplayName, SystemFunction.[Name] As FunctionName, SystemTranslate.[Value] As TranslateValue,SystemTranslate.LanguageId From SystemSecurityRoutes Join SystemFunction On FunctionId=SystemFunction.Id 
//Join SystemTranslate On SystemFunction.[Name]=SystemTranslate.[Key] 
//Where SystemTranslate.[Type]=5"
}
