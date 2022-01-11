using Microsoft.EntityFrameworkCore.Migrations;

namespace MES.Infra.Data.Migrations
{
    public partial class SystemSecurityRoutesView : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
                                Create View  SystemSecurityRoutesView
As
Select ActionName, ControllerName, CONCAT('/',ControllerName,'/',ActionName) As [Path], DisplayName, SystemFunction.[Name] As FunctionName, SystemTranslate.[Value] As TranslateValue,SystemTranslate.LanguageId From SystemSecurityRoutes Left Join SystemFunction On FunctionId=SystemFunction.Id 
Left Join SystemTranslate On SystemFunction.[Name]=SystemTranslate.[Key] 
Where IsNull(SystemTranslate.[Type], 5)=5");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"Drop View SystemSecurityRoutesView");
        }
    }
}
