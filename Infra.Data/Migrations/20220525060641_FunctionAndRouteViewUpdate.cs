using Microsoft.EntityFrameworkCore.Migrations;

namespace MES.Infra.Data.Migrations
{
    public partial class FunctionAndRouteViewUpdate : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"ALTER VIEW [dbo].[SystemFunctionWithTranslateView] as 
SELECT [s].[Code], [s].[Id], [s].[Name], [s].[Predecessor], [s0].[Id] as TranslateId, [s0].[RowId] as TranslateRowId, [s0].[LanguageId], [t0].[ControllerName], [t0].[ActionName], [t0].[QueryString], [s1].[ValidFrom] as HelpLastEdit
FROM [dbo].[SystemFunction] AS [s]
INNER JOIN [dbo].[SystemTranslate] AS [s0] ON [s].[Name] = [s0].[Key]
LEFT JOIN [dbo].[SystemHelp] AS [s1] ON [s0].[Id] = [s1].[SystemTranslateId]
LEFT JOIN (
    SELECT [t].[ControllerName], [t].[ActionName], [t].[QueryString], [t].[FunctionId]
    FROM (
        SELECT [s2].[ControllerName], [s2].[ActionName], [s2].[QueryString], [s2].[FunctionId], ROW_NUMBER() OVER(PARTITION BY [s2].[FunctionId] ORDER BY [s2].[Type]) AS [row]
        FROM [dbo].[SystemSecurityRoutes] AS [s2]
        WHERE [s2].[FunctionId] IS NOT NULL AND [s2].[Type] IN (0, 8)
    ) AS [t]
    WHERE [t].[row] <= 1
) AS [t0] ON [s].[Id] = [t0].[FunctionId]
WHERE (([s0].[Type] = 4)) AND ([s1].[Id] IS NULL OR [s1].[ValidTo] IS NULL)");

            migrationBuilder.Sql(@"
                                ALTER View SystemSecurityRoutesView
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
WHERE        (ISNULL(dbo.SystemTranslate.Type, 4) = 4)");

        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"ALTER VIEW [dbo].[SystemFunctionWithTranslateView] as 
SELECT [s].[Code], [s].[Id], [s].[Name], [s].[Predecessor], [s0].[Id] as TranslateId, [s0].[RowId] as TranslateRowId, [s0].[LanguageId], [t0].[ControllerName], [t0].[ActionName], [t0].[QueryString], [s1].[ValidFrom] as HelpLastEdit
FROM [dbo].[SystemFunction] AS [s]
INNER JOIN [dbo].[SystemTranslate] AS [s0] ON [s].[Name] = [s0].[Key]
LEFT JOIN [dbo].[SystemHelp] AS [s1] ON [s0].[Id] = [s1].[SystemTranslateId]
LEFT JOIN (
    SELECT [t].[ControllerName], [t].[ActionName], [t].[QueryString], [t].[FunctionId]
    FROM (
        SELECT [s2].[ControllerName], [s2].[ActionName], [s2].[QueryString], [s2].[FunctionId], ROW_NUMBER() OVER(PARTITION BY [s2].[FunctionId] ORDER BY [s2].[Type]) AS [row]
        FROM [dbo].[SystemSecurityRoutes] AS [s2]
        WHERE [s2].[FunctionId] IS NOT NULL AND [s2].[Type] IN (0, 8)
    ) AS [t]
    WHERE [t].[row] <= 1
) AS [t0] ON [s].[Id] = [t0].[FunctionId]
WHERE (([s0].[Type] = 5)) AND ([s1].[Id] IS NULL OR [s1].[ValidTo] IS NULL)");

            migrationBuilder.Sql(@"
                                ALTER View SystemSecurityRoutesView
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
    }
}
