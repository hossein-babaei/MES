namespace MES.Domain.Views
{
    public class SystemSecurityRoutesView
    {
        public int Id { get; set; }
        public string ActionName { get; set; }
        public string ControllerName { get; set; }
        public string Path { get; set; }
        public string DisplayName { get; set; }
        public long? FunctionId { get; set; }
        public string FunctionName { get; set; }
        public long? SubModuleId { get; set; }
        public string SubModuleName { get; set; }
        public string SubModuleShortName { get; set; }
        public long? ModuleId { get; set; }
        public string ModuleName { get; set; }
        public string ModuleShortName { get; set; }
        public string TranslateValue { get; set; }
        public long? LanguageId { get; set; }
    }

//@"
//                                Create View SystemSecurityRoutesView
//As
//SELECT        dbo.SystemSecurityRoutes.ActionName, dbo.SystemSecurityRoutes.ControllerName, '/' + dbo.SystemSecurityRoutes.ControllerName + '/' + dbo.SystemSecurityRoutes.ActionName AS Path, 
//                         dbo.SystemSecurityRoutes.DisplayName, dbo.SystemSecurityRoutes.FunctionId, dbo.SystemFunction.Name AS FunctionName, dbo.SystemTranslate.Value AS TranslateValue, dbo.SystemTranslate.LanguageId, 
//                         dbo.SystemFunction.SubModuleId, dbo.SystemSubModule.Name AS SubModuleName, dbo.SystemSubModule.ShortName AS SubModuleShortName, dbo.SystemSubModule.ModuleId, dbo.SystemModule.Name AS ModuleName,
//                          dbo.SystemModule.ShortName AS ModuleShortName
//FROM            dbo.SystemSubModule LEFT OUTER JOIN
//                         dbo.SystemModule ON dbo.SystemSubModule.ModuleId = dbo.SystemModule.Id RIGHT OUTER JOIN
//                         dbo.SystemFunction ON dbo.SystemSubModule.Id = dbo.SystemFunction.SubModuleId FULL OUTER JOIN
//                         dbo.SystemSecurityRoutes ON dbo.SystemFunction.Id = dbo.SystemSecurityRoutes.FunctionId FULL OUTER JOIN
//                         dbo.SystemTranslate ON dbo.SystemFunction.Name = dbo.SystemTranslate.[Key]
//WHERE        (ISNULL(dbo.SystemTranslate.Type, 4) = 4)"
}
