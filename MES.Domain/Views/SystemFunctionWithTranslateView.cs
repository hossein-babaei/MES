using System;

namespace MES.Domain.Views
{
    public class SystemFunctionWithTranslateView
    {
        public long Id { get; set; }
        public string Name { get; set; }
        public string ControllerName { get; set; }
        public string ActionName { get; set; }
        public string QueryString { get; set; }
        public string Code { get; set; }
        public int Predecessor { get; set; }
        public DateTime? HelpLastEdit { get; set; }
        public long LanguageId { get; set; }
        public long TranslateId { get; set; }
        public string TranslateRowId { get; set; }
    }

//@"CREATE VIEW [dbo].[SystemFunctionWithTranslateView] as 
//SELECT [s].[Code], [s].[Id], [s].[Name], [s].[Predecessor], [s0].[Id] as TranslateId, [s0].[RowId], [s0].[LanguageId], [t0].[ControllerName], [t0].[ActionName], [t0].[QueryString],  [s1].[ValidFrom]
//FROM [dbo].[SystemFunction] AS [s]
//INNER JOIN [dbo].[SystemTranslate] AS [s0] ON [s].[Name] = [s0].[Key]
//LEFT JOIN [dbo].[SystemHelp] AS [s1] ON [s0].[Id] = [s1].[SystemTranslateId]
//LEFT JOIN (
//    SELECT [t].[ControllerName], [t].[ActionName], [t].[QueryString], [t].[FunctionId]
//    FROM (
//        SELECT [s2].[ControllerName], [s2].[ActionName], [s2].[QueryString], [s2].[FunctionId], ROW_NUMBER() OVER(PARTITION BY [s2].[FunctionId] ORDER BY [s2].[Type]) AS [row]
//        FROM [dbo].[SystemSecurityRoutes] AS [s2]
//        WHERE [s2].[FunctionId] IS NOT NULL AND [s2].[Type] IN (0, 8)
//    ) AS [t]
//    WHERE [t].[row] <= 1
//) AS [t0] ON [s].[Id] = [t0].[FunctionId]
//WHERE (([s0].[Type] = 4)) AND ([s1].[Id] IS NULL OR [s1].[ValidTo] IS NULL)"
}
