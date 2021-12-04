using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace MES.Infra.Data.Migrations
{
    public partial class SystemUserListView : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"
                                Create View SystemUserListView as
                                    SELECT * ,CASE WHEN (SELECT  COUNT(1) FROM SystemUserRole WITH (NoLock) WHERE SystemUser.Id = SystemUserRole.UserId) > 0 THEN 1 ELSE 0 END AS HasRole
                                    FROM dbo.SystemUser WITH (NoLock); ");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.Sql(@"Drop View SystemUserListView");
        }
    }
}
