using System;

namespace MES.Domain.Views
{
    public class SystemHelpManagementView
    {
        public long Id { get; set; }
        public string TranslateKey { get; set; }
        public string RegionShortName { get; set; }
        public DateTime ValidFrom { get; set; }
        public DateTime? ValidTo { get; set; }
        public string Firstname { get; set; }
        public string Lastname { get; set; }
        public long SystemTranslateId { get; set; }
        public string RowId { get; set; }
    }

//    @"Create View SchedulerActionPlanView
//    AS
//    SELECT        dbo.SystemUser.Firstname, dbo.SystemUser.Lastname, dbo.SystemHelp.Id, dbo.SystemLanguage.RegionShortName, dbo.SystemHelp.SystemTranslateId, dbo.SystemTranslate.[Key] AS TranslateKey, 
//                         dbo.SystemHelp.ValidFrom, dbo.SystemHelp.ValidTo, dbo.SystemHelp.RowId
//FROM            dbo.SystemHelp INNER JOIN
//                         dbo.SystemLanguage ON dbo.SystemHelp.Id = dbo.SystemLanguage.Id INNER JOIN
//                         dbo.SystemTranslate ON dbo.SystemHelp.SystemTranslateId = dbo.SystemTranslate.Id AND dbo.SystemLanguage.Id = dbo.SystemTranslate.LanguageId INNER JOIN
//                         dbo.SystemUser ON dbo.SystemHelp.UserId = dbo.SystemUser.Id"
}
