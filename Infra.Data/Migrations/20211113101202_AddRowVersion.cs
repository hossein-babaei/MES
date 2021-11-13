using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace MES.Infra.Data.Migrations
{
    public partial class AddRowVersion : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<byte[]>(
                name: "RowVersion",
                schema: "dbo",
                table: "WorkflowTempInfo",
                type: "rowversion",
                rowVersion: true,
                nullable: false
                );

            migrationBuilder.AddColumn<byte[]>(
                name: "RowVersion",
                schema: "dbo",
                table: "WorkflowStepData",
                type: "rowversion",
                rowVersion: true,
                nullable: false
                );

            migrationBuilder.AddColumn<byte[]>(
                name: "RowVersion",
                schema: "dbo",
                table: "WorkflowStep",
                type: "rowversion",
                rowVersion: true,
                nullable: false
                );

            migrationBuilder.AddColumn<byte[]>(
                name: "RowVersion",
                schema: "dbo",
                table: "WorkflowRecipient",
                type: "rowversion",
                rowVersion: true,
                nullable: false
                );

            migrationBuilder.AddColumn<byte[]>(
                name: "RowVersion",
                schema: "dbo",
                table: "WorkflowProcessTemplate",
                type: "rowversion",
                rowVersion: true,
                nullable: false
                );

            migrationBuilder.AddColumn<byte[]>(
                name: "RowVersion",
                schema: "dbo",
                table: "WorkflowMessageCategory",
                type: "rowversion",
                rowVersion: true,
                nullable: false
                );

            migrationBuilder.AddColumn<byte[]>(
                name: "RowVersion",
                schema: "dbo",
                table: "WorkflowMessage",
                type: "rowversion",
                rowVersion: true,
                nullable: false
                );

            migrationBuilder.AddColumn<byte[]>(
                name: "RowVersion",
                schema: "dbo",
                table: "WorkflowInfo",
                type: "rowversion",
                rowVersion: true,
                nullable: false
                );

            migrationBuilder.AddColumn<byte[]>(
                name: "RowVersion",
                schema: "dbo",
                table: "SystemTranslate",
                type: "rowversion",
                rowVersion: true,
                nullable: false
                );

            migrationBuilder.AddColumn<byte[]>(
                name: "RowVersion",
                schema: "dbo",
                table: "SystemSubModule",
                type: "rowversion",
                rowVersion: true,
                nullable: false
                );

            migrationBuilder.AddColumn<byte[]>(
                name: "RowVersion",
                schema: "dbo",
                table: "SystemSecurityUserPermissionType",
                type: "rowversion",
                rowVersion: true,
                nullable: false
                );

            migrationBuilder.AddColumn<byte[]>(
                name: "RowVersion",
                schema: "dbo",
                table: "SystemSecurityUserPermissions",
                type: "rowversion",
                rowVersion: true,
                nullable: false
                );

            migrationBuilder.AddColumn<byte[]>(
                name: "RowVersion",
                schema: "dbo",
                table: "SystemSecurityRoutes",
                type: "rowversion",
                rowVersion: true,
                nullable: false
                );

            migrationBuilder.AddColumn<byte[]>(
                name: "RowVersion",
                schema: "dbo",
                table: "SystemSecurityRolePermissionType",
                type: "rowversion",
                rowVersion: true,
                nullable: false
                );

            migrationBuilder.AddColumn<byte[]>(
                name: "RowVersion",
                schema: "dbo",
                table: "SystemSecurityRolePermissions",
                type: "rowversion",
                rowVersion: true,
                nullable: false
                );

            migrationBuilder.AddColumn<byte[]>(
                name: "RowVersion",
                schema: "dbo",
                table: "SystemModule",
                type: "rowversion",
                rowVersion: true,
                nullable: false
                );

            migrationBuilder.AddColumn<byte[]>(
                name: "RowVersion",
                schema: "dbo",
                table: "SystemModelSearchDefaults",
                type: "rowversion",
                rowVersion: true,
                nullable: false
                );

            migrationBuilder.AddColumn<byte[]>(
                name: "RowVersion",
                schema: "dbo",
                table: "SystemModelProperties",
                type: "rowversion",
                rowVersion: true,
                nullable: false
                );

            migrationBuilder.AddColumn<byte[]>(
                name: "RowVersion",
                schema: "dbo",
                table: "SystemModel",
                type: "rowversion",
                rowVersion: true,
                nullable: false
                );

            migrationBuilder.AddColumn<byte[]>(
                name: "RowVersion",
                schema: "dbo",
                table: "SystemMailReceiver",
                type: "rowversion",
                rowVersion: true,
                nullable: false
                );

            migrationBuilder.AddColumn<byte[]>(
                name: "RowVersion",
                schema: "dbo",
                table: "SystemMail",
                type: "rowversion",
                rowVersion: true,
                nullable: false
                );

            migrationBuilder.AddColumn<byte[]>(
                name: "RowVersion",
                schema: "dbo",
                table: "SystemLoginSlider",
                type: "rowversion",
                rowVersion: true,
                nullable: false
                );

            migrationBuilder.AddColumn<byte[]>(
                name: "RowVersion",
                schema: "dbo",
                table: "SystemLanguage",
                type: "rowversion",
                rowVersion: true,
                nullable: false
                );

            migrationBuilder.AddColumn<byte[]>(
                name: "RowVersion",
                schema: "dbo",
                table: "SystemHelp",
                type: "rowversion",
                rowVersion: true,
                nullable: false
                );

            migrationBuilder.AddColumn<byte[]>(
                name: "RowVersion",
                schema: "dbo",
                table: "SystemFunction",
                type: "rowversion",
                rowVersion: true,
                nullable: false
                );

            migrationBuilder.AddColumn<byte[]>(
                name: "RowVersion",
                schema: "dbo",
                table: "SystemEnumValues",
                type: "rowversion",
                rowVersion: true,
                nullable: false
                );

            migrationBuilder.AddColumn<byte[]>(
                name: "RowVersion",
                schema: "dbo",
                table: "SystemEnum",
                type: "rowversion",
                rowVersion: true,
                nullable: false
                );

            migrationBuilder.AddColumn<byte[]>(
                name: "RowVersion",
                schema: "dbo",
                table: "SystemCompanySmsTemplate",
                type: "rowversion",
                rowVersion: true,
                nullable: false
                );

            migrationBuilder.AddColumn<byte[]>(
                name: "RowVersion",
                schema: "dbo",
                table: "SystemCompanySmsSetting",
                type: "rowversion",
                rowVersion: true,
                nullable: false
                );

            migrationBuilder.AddColumn<byte[]>(
                name: "RowVersion",
                schema: "dbo",
                table: "SystemCompanyMailSetting",
                type: "rowversion",
                rowVersion: true,
                nullable: false
                );

            migrationBuilder.AddColumn<byte[]>(
                name: "RowVersion",
                schema: "dbo",
                table: "SystemCompany",
                type: "rowversion",
                rowVersion: true,
                nullable: false
                );

            migrationBuilder.AddColumn<byte[]>(
                name: "RowVersion",
                schema: "dbo",
                table: "SystemColumn",
                type: "rowversion",
                rowVersion: true,
                nullable: false
                );

            migrationBuilder.AddColumn<byte[]>(
                name: "RowVersion",
                schema: "dbo",
                table: "SystemAttachment",
                type: "rowversion",
                rowVersion: true,
                nullable: false
                );

            migrationBuilder.AddColumn<byte[]>(
                name: "RowVersion",
                schema: "dbo",
                table: "SupportTicketingType",
                type: "rowversion",
                rowVersion: true,
                nullable: false
                );

            migrationBuilder.AddColumn<byte[]>(
                name: "RowVersion",
                schema: "dbo",
                table: "SupportTicketingSupporterAccess",
                type: "rowversion",
                rowVersion: true,
                nullable: false
                );

            migrationBuilder.AddColumn<byte[]>(
                name: "RowVersion",
                schema: "dbo",
                table: "SupportTicketingSupporter",
                type: "rowversion",
                rowVersion: true,
                nullable: false
                );

            migrationBuilder.AddColumn<byte[]>(
                name: "RowVersion",
                schema: "dbo",
                table: "SupportTicketingRoom",
                type: "rowversion",
                rowVersion: true,
                nullable: false
                );

            migrationBuilder.AddColumn<byte[]>(
                name: "RowVersion",
                schema: "dbo",
                table: "SupportTicketingMessage",
                type: "rowversion",
                rowVersion: true,
                nullable: false
                );

            migrationBuilder.AddColumn<byte[]>(
                name: "RowVersion",
                schema: "dbo",
                table: "SchedulerPlan",
                type: "rowversion",
                rowVersion: true,
                nullable: false
                );

            migrationBuilder.AddColumn<byte[]>(
                name: "RowVersion",
                schema: "dbo",
                table: "SchedulerActionPlan",
                type: "rowversion",
                rowVersion: true,
                nullable: false
                );

            migrationBuilder.AddColumn<byte[]>(
                name: "RowVersion",
                schema: "dbo",
                table: "SchedulerAction",
                type: "rowversion",
                rowVersion: true,
                nullable: false
                );

            migrationBuilder.AddColumn<byte[]>(
                name: "RowVersion",
                schema: "dbo",
                table: "NavigationMapType",
                type: "rowversion",
                rowVersion: true,
                nullable: false
                );

            migrationBuilder.AddColumn<byte[]>(
                name: "RowVersion",
                schema: "dbo",
                table: "NavigationMapIconGallery",
                type: "rowversion",
                rowVersion: true,
                nullable: false
                );

            migrationBuilder.AddColumn<byte[]>(
                name: "RowVersion",
                schema: "dbo",
                table: "NavigationMap",
                type: "rowversion",
                rowVersion: true,
                nullable: false
                );

            migrationBuilder.AddColumn<byte[]>(
                name: "RowVersion",
                schema: "dbo",
                table: "MessageUsersStatuses",
                type: "rowversion",
                rowVersion: true,
                nullable: false
                );

            migrationBuilder.AddColumn<byte[]>(
                name: "RowVersion",
                schema: "dbo",
                table: "MessageRoomUser",
                type: "rowversion",
                rowVersion: true,
                nullable: false
                );

            migrationBuilder.AddColumn<byte[]>(
                name: "RowVersion",
                schema: "dbo",
                table: "MessageRoom",
                type: "rowversion",
                rowVersion: true,
                nullable: false
                );

            migrationBuilder.AddColumn<byte[]>(
                name: "RowVersion",
                schema: "dbo",
                table: "MessageRecipient",
                type: "rowversion",
                rowVersion: true,
                nullable: false
                );

            migrationBuilder.AddColumn<byte[]>(
                name: "RowVersion",
                schema: "dbo",
                table: "MessageGroup",
                type: "rowversion",
                rowVersion: true,
                nullable: false
                );

            migrationBuilder.AddColumn<byte[]>(
                name: "RowVersion",
                schema: "dbo",
                table: "Message",
                type: "rowversion",
                rowVersion: true,
                nullable: false
                );
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "RowVersion",
                schema: "dbo",
                table: "WorkflowTempInfo");

            migrationBuilder.DropColumn(
                name: "RowVersion",
                schema: "dbo",
                table: "WorkflowStepData");

            migrationBuilder.DropColumn(
                name: "RowVersion",
                schema: "dbo",
                table: "WorkflowStep");

            migrationBuilder.DropColumn(
                name: "RowVersion",
                schema: "dbo",
                table: "WorkflowRecipient");

            migrationBuilder.DropColumn(
                name: "RowVersion",
                schema: "dbo",
                table: "WorkflowProcessTemplate");

            migrationBuilder.DropColumn(
                name: "RowVersion",
                schema: "dbo",
                table: "WorkflowMessageCategory");

            migrationBuilder.DropColumn(
                name: "RowVersion",
                schema: "dbo",
                table: "WorkflowMessage");

            migrationBuilder.DropColumn(
                name: "RowVersion",
                schema: "dbo",
                table: "WorkflowInfo");

            migrationBuilder.DropColumn(
                name: "RowVersion",
                schema: "dbo",
                table: "SystemTranslate");

            migrationBuilder.DropColumn(
                name: "RowVersion",
                schema: "dbo",
                table: "SystemSubModule");

            migrationBuilder.DropColumn(
                name: "RowVersion",
                schema: "dbo",
                table: "SystemSecurityUserPermissionType");

            migrationBuilder.DropColumn(
                name: "RowVersion",
                schema: "dbo",
                table: "SystemSecurityUserPermissions");

            migrationBuilder.DropColumn(
                name: "RowVersion",
                schema: "dbo",
                table: "SystemSecurityRoutes");

            migrationBuilder.DropColumn(
                name: "RowVersion",
                schema: "dbo",
                table: "SystemSecurityRolePermissionType");

            migrationBuilder.DropColumn(
                name: "RowVersion",
                schema: "dbo",
                table: "SystemSecurityRolePermissions");

            migrationBuilder.DropColumn(
                name: "RowVersion",
                schema: "dbo",
                table: "SystemModule");

            migrationBuilder.DropColumn(
                name: "RowVersion",
                schema: "dbo",
                table: "SystemModelSearchDefaults");

            migrationBuilder.DropColumn(
                name: "RowVersion",
                schema: "dbo",
                table: "SystemModelProperties");

            migrationBuilder.DropColumn(
                name: "RowVersion",
                schema: "dbo",
                table: "SystemModel");

            migrationBuilder.DropColumn(
                name: "RowVersion",
                schema: "dbo",
                table: "SystemMailReceiver");

            migrationBuilder.DropColumn(
                name: "RowVersion",
                schema: "dbo",
                table: "SystemMail");

            migrationBuilder.DropColumn(
                name: "RowVersion",
                schema: "dbo",
                table: "SystemLoginSlider");

            migrationBuilder.DropColumn(
                name: "RowVersion",
                schema: "dbo",
                table: "SystemLanguage");

            migrationBuilder.DropColumn(
                name: "RowVersion",
                schema: "dbo",
                table: "SystemHelp");

            migrationBuilder.DropColumn(
                name: "RowVersion",
                schema: "dbo",
                table: "SystemFunction");

            migrationBuilder.DropColumn(
                name: "RowVersion",
                schema: "dbo",
                table: "SystemEnumValues");

            migrationBuilder.DropColumn(
                name: "RowVersion",
                schema: "dbo",
                table: "SystemEnum");

            migrationBuilder.DropColumn(
                name: "RowVersion",
                schema: "dbo",
                table: "SystemCompanySmsTemplate");

            migrationBuilder.DropColumn(
                name: "RowVersion",
                schema: "dbo",
                table: "SystemCompanySmsSetting");

            migrationBuilder.DropColumn(
                name: "RowVersion",
                schema: "dbo",
                table: "SystemCompanyMailSetting");

            migrationBuilder.DropColumn(
                name: "RowVersion",
                schema: "dbo",
                table: "SystemCompany");

            migrationBuilder.DropColumn(
                name: "RowVersion",
                schema: "dbo",
                table: "SystemColumn");

            migrationBuilder.DropColumn(
                name: "RowVersion",
                schema: "dbo",
                table: "SystemAttachment");

            migrationBuilder.DropColumn(
                name: "RowVersion",
                schema: "dbo",
                table: "SupportTicketingType");

            migrationBuilder.DropColumn(
                name: "RowVersion",
                schema: "dbo",
                table: "SupportTicketingSupporterAccess");

            migrationBuilder.DropColumn(
                name: "RowVersion",
                schema: "dbo",
                table: "SupportTicketingSupporter");

            migrationBuilder.DropColumn(
                name: "RowVersion",
                schema: "dbo",
                table: "SupportTicketingRoom");

            migrationBuilder.DropColumn(
                name: "RowVersion",
                schema: "dbo",
                table: "SupportTicketingMessage");

            migrationBuilder.DropColumn(
                name: "RowVersion",
                schema: "dbo",
                table: "SchedulerPlan");

            migrationBuilder.DropColumn(
                name: "RowVersion",
                schema: "dbo",
                table: "SchedulerActionPlan");

            migrationBuilder.DropColumn(
                name: "RowVersion",
                schema: "dbo",
                table: "SchedulerAction");

            migrationBuilder.DropColumn(
                name: "RowVersion",
                schema: "dbo",
                table: "NavigationMapType");

            migrationBuilder.DropColumn(
                name: "RowVersion",
                schema: "dbo",
                table: "NavigationMapIconGallery");

            migrationBuilder.DropColumn(
                name: "RowVersion",
                schema: "dbo",
                table: "NavigationMap");

            migrationBuilder.DropColumn(
                name: "RowVersion",
                schema: "dbo",
                table: "MessageUsersStatuses");

            migrationBuilder.DropColumn(
                name: "RowVersion",
                schema: "dbo",
                table: "MessageRoomUser");

            migrationBuilder.DropColumn(
                name: "RowVersion",
                schema: "dbo",
                table: "MessageRoom");

            migrationBuilder.DropColumn(
                name: "RowVersion",
                schema: "dbo",
                table: "MessageRecipient");

            migrationBuilder.DropColumn(
                name: "RowVersion",
                schema: "dbo",
                table: "MessageGroup");

            migrationBuilder.DropColumn(
                name: "RowVersion",
                schema: "dbo",
                table: "Message");
        }
    }
}
