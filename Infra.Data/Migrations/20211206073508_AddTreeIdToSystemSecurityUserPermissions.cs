using Microsoft.EntityFrameworkCore.Migrations;

namespace MES.Infra.Data.Migrations
{
    public partial class AddTreeIdToSystemSecurityUserPermissions : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "TreeId",
                schema: "dbo",
                table: "SystemSecurityUserPermissions",
                type: "nvarchar(max)",
                nullable: false,
                defaultValue: "");

            migrationBuilder.Sql(@"Create FUNCTION [dbo].[CreateSecurityUserPermissionTreeId] (@ChildId  bigint)
                                    RETURNS nvarchar(max)
                                    BEGIN

                                    Declare @TreeId nvarchar(500)
                                    Declare @ParentId bigint

                                    DECLARE @Counter  AS bigint
                                    SET @Counter = 0

                                    Select @TreeId = '/' + Case When
                                    ISNULL(ParentId, 0) = 0
                                    then ''
                                    else convert(nvarchar(19), ParentId)
                                    end
                                    + '/' + Convert(nvarchar(19), Id), 
                                    @ParentId = ParentId From SystemSecurityUserPermissions Where Id = @ChildId

                                    While ISNULL((Select ParentId From SystemSecurityUserPermissions Where Id = @ParentId), 0) <> 0


                                        Begin
                                            SET @ParentId = (Select ParentId From SystemSecurityUserPermissions Where Id = @ParentId)		
		                                    Select @TreeId = CASE WHEN @ParentId = 0 THEN '' ELSE '/' END + (Select Convert(nvarchar(19), Id) + '/' From SystemSecurityUserPermissions Where Id = @ParentID) +@TreeId

                                            SET @Counter = @Counter + 1

                                            IF @Counter > 30

                                                RETURN '@Nothing'

                                        End


                                      Return   REPLACE(@TreeId, '//', '/') + '/'
                                    END
                                    ");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "TreeId",
                schema: "dbo",
                table: "SystemSecurityUserPermissions");

            migrationBuilder.Sql("Drop FUNCTION [dbo].[CreateSecurityUserPermissionTreeId]");
        }
    }
}
