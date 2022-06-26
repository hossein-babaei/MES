using Microsoft.EntityFrameworkCore.Migrations;

namespace MES.Infra.Data.Migrations
{
    public partial class SystemHelpManagementViewUpdate : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"Alter View SystemHelpManagementView
        AS
        SELECT dbo.SystemUser.Firstname, dbo.SystemUser.Lastname, dbo.SystemHelp.Id, dbo.SystemLanguage.RegionShortName, dbo.SystemHelp.SystemTranslateId, dbo.SystemTranslate.[Key] AS TranslateKey,
                             dbo.SystemHelp.ValidFrom, dbo.SystemHelp.ValidTo, dbo.SystemHelp.RowId
    FROM            dbo.SystemHelp INNER JOIN
                             dbo.SystemTranslate ON dbo.SystemHelp.SystemTranslateId = dbo.SystemTranslate.Id INNER JOIN
                             dbo.SystemLanguage ON dbo.SystemTranslate.LanguageId = dbo.SystemLanguage.Id INNER JOIN
                             dbo.SystemUser ON dbo.SystemHelp.UserId = dbo.SystemUser.Id");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"Alter View SystemHelpManagementView
    AS
    SELECT        dbo.SystemUser.Firstname, dbo.SystemUser.Lastname, dbo.SystemHelp.Id, dbo.SystemLanguage.RegionShortName, dbo.SystemHelp.SystemTranslateId, dbo.SystemTranslate.[Key] AS TranslateKey, 
                         dbo.SystemHelp.ValidFrom, dbo.SystemHelp.ValidTo, dbo.SystemHelp.RowId
FROM            dbo.SystemHelp INNER JOIN
                         dbo.SystemLanguage ON dbo.SystemHelp.Id = dbo.SystemLanguage.Id INNER JOIN
                         dbo.SystemTranslate ON dbo.SystemHelp.SystemTranslateId = dbo.SystemTranslate.Id AND dbo.SystemLanguage.Id = dbo.SystemTranslate.LanguageId INNER JOIN
                         dbo.SystemUser ON dbo.SystemHelp.UserId = dbo.SystemUser.Id");
        }
    }
}
