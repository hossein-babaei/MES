using Microsoft.EntityFrameworkCore.Migrations;

namespace MES.Infra.Data.Migrations
{
    public partial class SystemSecurityRoutesView : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
                                Create View SystemSecurityRoutesView
As
SELECT        dbo.SystemSecurityRoutes.ActionName, dbo.SystemSecurityRoutes.ControllerName, '/' + dbo.SystemSecurityRoutes.ControllerName + '/' + dbo.SystemSecurityRoutes.ActionName AS Path, 
                         dbo.SystemSecurityRoutes.DisplayName, dbo.SystemSecurityRoutes.FunctionId, dbo.SystemFunction.Name AS FunctionName, dbo.SystemTranslate.Value AS TranslateValue, dbo.SystemTranslate.LanguageId, 
                         dbo.SystemFunction.SubModuleId, dbo.SystemSubModule.Name AS SubModuleName, dbo.SystemSubModule.ShortName AS SubModuleShortName, dbo.SystemSubModule.ModuleId, dbo.SystemModule.Name AS ModuleName,
                          dbo.SystemModule.ShortName AS ModuleShortName
FROM            dbo.SystemSubModule LEFT OUTER JOIN
                         dbo.SystemModule ON dbo.SystemSubModule.ModuleId = dbo.SystemModule.Id RIGHT OUTER JOIN
                         dbo.SystemFunction ON dbo.SystemSubModule.Id = dbo.SystemFunction.SubModuleId FULL OUTER JOIN
                         dbo.SystemSecurityRoutes ON dbo.SystemFunction.Id = dbo.SystemSecurityRoutes.FunctionId FULL OUTER JOIN
                         dbo.SystemTranslate ON dbo.SystemFunction.Name = dbo.SystemTranslate.[Key]
WHERE        (ISNULL(dbo.SystemTranslate.Type, 5) = 5)");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"Drop View SystemSecurityRoutesView");
        }
    }
}
