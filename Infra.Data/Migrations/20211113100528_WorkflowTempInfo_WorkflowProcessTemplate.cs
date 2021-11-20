using System;
using Microsoft.EntityFrameworkCore.Migrations;

namespace MES.Infra.Data.Migrations
{
    public partial class WorkflowTempInfo_WorkflowProcessTemplate : Migration
    {
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_WorkflowStepData_RowId",
                schema: "dbo",
                table: "WorkflowStepData");

            migrationBuilder.DropIndex(
                name: "IX_WorkflowStep_RowId",
                schema: "dbo",
                table: "WorkflowStep");

            migrationBuilder.DropIndex(
                name: "IX_WorkflowRecipient_RowId",
                schema: "dbo",
                table: "WorkflowRecipient");

            migrationBuilder.DropIndex(
                name: "IX_WorkflowMessageCategory_RowId",
                schema: "dbo",
                table: "WorkflowMessageCategory");

            migrationBuilder.DropIndex(
                name: "IX_WorkflowMessage_RowId",
                schema: "dbo",
                table: "WorkflowMessage");

            migrationBuilder.DropIndex(
                name: "IX_WorkflowInfo_RowId",
                schema: "dbo",
                table: "WorkflowInfo");

            migrationBuilder.DropIndex(
                name: "IX_SystemTranslate_RowId",
                schema: "dbo",
                table: "SystemTranslate");

            migrationBuilder.DropIndex(
                name: "IX_SystemSubModule_RowId",
                schema: "dbo",
                table: "SystemSubModule");

            migrationBuilder.DropIndex(
                name: "IX_SystemSecurityUserPermissionType_RowId",
                schema: "dbo",
                table: "SystemSecurityUserPermissionType");

            migrationBuilder.DropIndex(
                name: "IX_SystemSecurityUserPermissions_RowId",
                schema: "dbo",
                table: "SystemSecurityUserPermissions");

            migrationBuilder.DropIndex(
                name: "IX_SystemSecurityRoutes_RowId",
                schema: "dbo",
                table: "SystemSecurityRoutes");

            migrationBuilder.DropIndex(
                name: "IX_SystemSecurityRolePermissionType_RowId",
                schema: "dbo",
                table: "SystemSecurityRolePermissionType");

            migrationBuilder.DropIndex(
                name: "IX_SystemSecurityRolePermissions_RowId",
                schema: "dbo",
                table: "SystemSecurityRolePermissions");

            migrationBuilder.DropIndex(
                name: "IX_SystemModule_RowId",
                schema: "dbo",
                table: "SystemModule");

            migrationBuilder.DropIndex(
                name: "IX_SystemModelProperties_RowId",
                schema: "dbo",
                table: "SystemModelProperties");

            migrationBuilder.DropIndex(
                name: "IX_SystemModel_RowId",
                schema: "dbo",
                table: "SystemModel");

            migrationBuilder.DropIndex(
                name: "IX_SystemMailReceiver_RowId",
                schema: "dbo",
                table: "SystemMailReceiver");

            migrationBuilder.DropIndex(
                name: "IX_SystemMail_RowId",
                schema: "dbo",
                table: "SystemMail");

            migrationBuilder.DropIndex(
                name: "IX_SystemLoginSlider_RowId",
                schema: "dbo",
                table: "SystemLoginSlider");

            migrationBuilder.DropIndex(
                name: "IX_SystemLanguage_RowId",
                schema: "dbo",
                table: "SystemLanguage");

            migrationBuilder.DropIndex(
                name: "IX_SystemHelp_RowId",
                schema: "dbo",
                table: "SystemHelp");

            migrationBuilder.DropIndex(
                name: "IX_SystemFunction_RowId",
                schema: "dbo",
                table: "SystemFunction");

            migrationBuilder.DropIndex(
                name: "IX_SystemEnumValues_RowId",
                schema: "dbo",
                table: "SystemEnumValues");

            migrationBuilder.DropIndex(
                name: "IX_SystemEnum_RowId",
                schema: "dbo",
                table: "SystemEnum");

            migrationBuilder.DropIndex(
                name: "IX_SystemCompanySmsTemplate_RowId",
                schema: "dbo",
                table: "SystemCompanySmsTemplate");

            migrationBuilder.DropIndex(
                name: "IX_SystemCompanySmsSetting_RowId",
                schema: "dbo",
                table: "SystemCompanySmsSetting");

            migrationBuilder.DropIndex(
                name: "IX_SystemCompanyMailSetting_RowId",
                schema: "dbo",
                table: "SystemCompanyMailSetting");

            migrationBuilder.DropIndex(
                name: "IX_SystemColumn_RowId",
                schema: "dbo",
                table: "SystemColumn");

            migrationBuilder.DropIndex(
                name: "IX_SystemAttachment_RowId",
                schema: "dbo",
                table: "SystemAttachment");

            migrationBuilder.DropIndex(
                name: "IX_SupportTicketingType_RowId",
                schema: "dbo",
                table: "SupportTicketingType");

            migrationBuilder.DropIndex(
                name: "IX_SupportTicketingSupporterAccess_RowId",
                schema: "dbo",
                table: "SupportTicketingSupporterAccess");

            migrationBuilder.DropIndex(
                name: "IX_SupportTicketingSupporter_RowId",
                schema: "dbo",
                table: "SupportTicketingSupporter");

            migrationBuilder.DropIndex(
                name: "IX_SupportTicketingRoom_RowId",
                schema: "dbo",
                table: "SupportTicketingRoom");

            migrationBuilder.DropIndex(
                name: "IX_SupportTicketingMessage_RowId",
                schema: "dbo",
                table: "SupportTicketingMessage");

            migrationBuilder.DropIndex(
                name: "IX_SchedulerPlan_RowId",
                schema: "dbo",
                table: "SchedulerPlan");

            migrationBuilder.DropIndex(
                name: "IX_SchedulerActionPlan_RowId",
                schema: "dbo",
                table: "SchedulerActionPlan");

            migrationBuilder.DropIndex(
                name: "IX_SchedulerAction_RowId",
                schema: "dbo",
                table: "SchedulerAction");

            migrationBuilder.DropIndex(
                name: "IX_NavigationMapType_RowId",
                schema: "dbo",
                table: "NavigationMapType");

            migrationBuilder.DropIndex(
                name: "IX_NavigationMapIconGallery_RowId",
                schema: "dbo",
                table: "NavigationMapIconGallery");

            migrationBuilder.DropIndex(
                name: "IX_NavigationMap_RowId",
                schema: "dbo",
                table: "NavigationMap");

            migrationBuilder.DropIndex(
                name: "IX_MessageUsersStatuses_RowId",
                schema: "dbo",
                table: "MessageUsersStatuses");

            migrationBuilder.DropIndex(
                name: "IX_MessageRoomUser_RowId",
                schema: "dbo",
                table: "MessageRoomUser");

            migrationBuilder.DropIndex(
                name: "IX_MessageRoom_RowId",
                schema: "dbo",
                table: "MessageRoom");

            migrationBuilder.DropIndex(
                name: "IX_MessageRecipient_RowId",
                schema: "dbo",
                table: "MessageRecipient");

            migrationBuilder.DropIndex(
                name: "IX_MessageGroup_RowId",
                schema: "dbo",
                table: "MessageGroup");

            migrationBuilder.DropIndex(
                name: "IX_Message_RowId",
                schema: "dbo",
                table: "Message");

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

            migrationBuilder.RenameColumn(
                name: "Sequence",
                schema: "dbo",
                table: "WorkflowInfo",
                newName: "WorkflowProcessTemplateId");

            migrationBuilder.AlterColumn<string>(
                name: "RowId",
                schema: "dbo",
                table: "WorkflowStepData",
                type: "nvarchar(36)",
                maxLength: 36,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(36)",
                oldMaxLength: 36,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "RowId",
                schema: "dbo",
                table: "WorkflowStep",
                type: "nvarchar(36)",
                maxLength: 36,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(36)",
                oldMaxLength: 36,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "RowId",
                schema: "dbo",
                table: "WorkflowRecipient",
                type: "nvarchar(36)",
                maxLength: 36,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(36)",
                oldMaxLength: 36,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "RowId",
                schema: "dbo",
                table: "WorkflowMessageCategory",
                type: "nvarchar(36)",
                maxLength: 36,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(36)",
                oldMaxLength: 36,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "RowId",
                schema: "dbo",
                table: "WorkflowMessage",
                type: "nvarchar(36)",
                maxLength: 36,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(36)",
                oldMaxLength: 36,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "RowId",
                schema: "dbo",
                table: "WorkflowInfo",
                type: "nvarchar(36)",
                maxLength: 36,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(36)",
                oldMaxLength: 36,
                oldNullable: true);

            migrationBuilder.AddColumn<bool>(
                name: "IsClosed",
                schema: "dbo",
                table: "WorkflowInfo",
                type: "bit",
                nullable: false,
                defaultValue: false);

            migrationBuilder.AlterColumn<string>(
                name: "RowId",
                schema: "dbo",
                table: "SystemTranslate",
                type: "nvarchar(36)",
                maxLength: 36,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(36)",
                oldMaxLength: 36,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "RowId",
                schema: "dbo",
                table: "SystemSubModule",
                type: "nvarchar(36)",
                maxLength: 36,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(36)",
                oldMaxLength: 36,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "RowId",
                schema: "dbo",
                table: "SystemSecurityUserPermissionType",
                type: "nvarchar(36)",
                maxLength: 36,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(36)",
                oldMaxLength: 36,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "RowId",
                schema: "dbo",
                table: "SystemSecurityUserPermissions",
                type: "nvarchar(36)",
                maxLength: 36,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(36)",
                oldMaxLength: 36,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "RowId",
                schema: "dbo",
                table: "SystemSecurityRoutes",
                type: "nvarchar(36)",
                maxLength: 36,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(36)",
                oldMaxLength: 36,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "RowId",
                schema: "dbo",
                table: "SystemSecurityRolePermissionType",
                type: "nvarchar(36)",
                maxLength: 36,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(36)",
                oldMaxLength: 36,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "RowId",
                schema: "dbo",
                table: "SystemSecurityRolePermissions",
                type: "nvarchar(36)",
                maxLength: 36,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(36)",
                oldMaxLength: 36,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "RowId",
                schema: "dbo",
                table: "SystemModule",
                type: "nvarchar(36)",
                maxLength: 36,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(36)",
                oldMaxLength: 36,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "RowId",
                schema: "dbo",
                table: "SystemModelSearchDefaults",
                type: "nvarchar(36)",
                maxLength: 36,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(36)",
                oldMaxLength: 36,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "RowId",
                schema: "dbo",
                table: "SystemModelProperties",
                type: "nvarchar(36)",
                maxLength: 36,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(36)",
                oldMaxLength: 36,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "RowId",
                schema: "dbo",
                table: "SystemModel",
                type: "nvarchar(36)",
                maxLength: 36,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(36)",
                oldMaxLength: 36,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "RowId",
                schema: "dbo",
                table: "SystemMailReceiver",
                type: "nvarchar(36)",
                maxLength: 36,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(36)",
                oldMaxLength: 36,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "RowId",
                schema: "dbo",
                table: "SystemMail",
                type: "nvarchar(36)",
                maxLength: 36,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(36)",
                oldMaxLength: 36,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "RowId",
                schema: "dbo",
                table: "SystemLoginSlider",
                type: "nvarchar(36)",
                maxLength: 36,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(36)",
                oldMaxLength: 36,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "RowId",
                schema: "dbo",
                table: "SystemLanguage",
                type: "nvarchar(36)",
                maxLength: 36,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(36)",
                oldMaxLength: 36,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "RowId",
                schema: "dbo",
                table: "SystemHelp",
                type: "nvarchar(36)",
                maxLength: 36,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(36)",
                oldMaxLength: 36,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "RowId",
                schema: "dbo",
                table: "SystemFunction",
                type: "nvarchar(36)",
                maxLength: 36,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(36)",
                oldMaxLength: 36,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "RowId",
                schema: "dbo",
                table: "SystemEnumValues",
                type: "nvarchar(36)",
                maxLength: 36,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(36)",
                oldMaxLength: 36,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "RowId",
                schema: "dbo",
                table: "SystemEnum",
                type: "nvarchar(36)",
                maxLength: 36,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(36)",
                oldMaxLength: 36,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "RowId",
                schema: "dbo",
                table: "SystemCompanySmsTemplate",
                type: "nvarchar(36)",
                maxLength: 36,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(36)",
                oldMaxLength: 36,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "RowId",
                schema: "dbo",
                table: "SystemCompanySmsSetting",
                type: "nvarchar(36)",
                maxLength: 36,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(36)",
                oldMaxLength: 36,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "RowId",
                schema: "dbo",
                table: "SystemCompanyMailSetting",
                type: "nvarchar(36)",
                maxLength: 36,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(36)",
                oldMaxLength: 36,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "RowId",
                schema: "dbo",
                table: "SystemCompany",
                type: "nvarchar(36)",
                maxLength: 36,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(36)",
                oldMaxLength: 36,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "RowId",
                schema: "dbo",
                table: "SystemColumn",
                type: "nvarchar(36)",
                maxLength: 36,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(36)",
                oldMaxLength: 36,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "RowId",
                schema: "dbo",
                table: "SystemAttachment",
                type: "nvarchar(36)",
                maxLength: 36,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(36)",
                oldMaxLength: 36,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "RowId",
                schema: "dbo",
                table: "SupportTicketingType",
                type: "nvarchar(36)",
                maxLength: 36,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(36)",
                oldMaxLength: 36,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "RowId",
                schema: "dbo",
                table: "SupportTicketingSupporterAccess",
                type: "nvarchar(36)",
                maxLength: 36,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(36)",
                oldMaxLength: 36,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "RowId",
                schema: "dbo",
                table: "SupportTicketingSupporter",
                type: "nvarchar(36)",
                maxLength: 36,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(36)",
                oldMaxLength: 36,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "RowId",
                schema: "dbo",
                table: "SupportTicketingRoom",
                type: "nvarchar(36)",
                maxLength: 36,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(36)",
                oldMaxLength: 36,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "RowId",
                schema: "dbo",
                table: "SupportTicketingMessage",
                type: "nvarchar(36)",
                maxLength: 36,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(36)",
                oldMaxLength: 36,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "RowId",
                schema: "dbo",
                table: "SchedulerPlan",
                type: "nvarchar(36)",
                maxLength: 36,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(36)",
                oldMaxLength: 36,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "RowId",
                schema: "dbo",
                table: "SchedulerActionPlan",
                type: "nvarchar(36)",
                maxLength: 36,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(36)",
                oldMaxLength: 36,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "RowId",
                schema: "dbo",
                table: "SchedulerAction",
                type: "nvarchar(36)",
                maxLength: 36,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(36)",
                oldMaxLength: 36,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "RowId",
                schema: "dbo",
                table: "NavigationMapType",
                type: "nvarchar(36)",
                maxLength: 36,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(36)",
                oldMaxLength: 36,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "RowId",
                schema: "dbo",
                table: "NavigationMapIconGallery",
                type: "nvarchar(36)",
                maxLength: 36,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(36)",
                oldMaxLength: 36,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "RowId",
                schema: "dbo",
                table: "NavigationMap",
                type: "nvarchar(36)",
                maxLength: 36,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(36)",
                oldMaxLength: 36,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "RowId",
                schema: "dbo",
                table: "MessageUsersStatuses",
                type: "nvarchar(36)",
                maxLength: 36,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(36)",
                oldMaxLength: 36,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "RowId",
                schema: "dbo",
                table: "MessageRoomUser",
                type: "nvarchar(36)",
                maxLength: 36,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(36)",
                oldMaxLength: 36,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "RowId",
                schema: "dbo",
                table: "MessageRoom",
                type: "nvarchar(36)",
                maxLength: 36,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(36)",
                oldMaxLength: 36,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "RowId",
                schema: "dbo",
                table: "MessageRecipient",
                type: "nvarchar(36)",
                maxLength: 36,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(36)",
                oldMaxLength: 36,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "RowId",
                schema: "dbo",
                table: "MessageGroup",
                type: "nvarchar(36)",
                maxLength: 36,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(36)",
                oldMaxLength: 36,
                oldNullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "RowId",
                schema: "dbo",
                table: "Message",
                type: "nvarchar(36)",
                maxLength: 36,
                nullable: false,
                defaultValue: "",
                oldClrType: typeof(string),
                oldType: "nvarchar(36)",
                oldMaxLength: 36,
                oldNullable: true);

            migrationBuilder.CreateTable(
                name: "WorkflowProcessTemplate",
                schema: "dbo",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Title = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CreateDateTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    LastModifiedDateTime = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CreatorId = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: false),
                    ModifierUserId = table.Column<string>(type: "nvarchar(450)", maxLength: 450, nullable: true),
                    RowId = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WorkflowProcessTemplate", x => x.Id);
                    table.ForeignKey(
                        name: "FK_WorkflowProcessTemplate_SystemUser_CreatorId",
                        column: x => x.CreatorId,
                        principalSchema: "dbo",
                        principalTable: "SystemUser",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_WorkflowProcessTemplate_SystemUser_ModifierUserId",
                        column: x => x.ModifierUserId,
                        principalSchema: "dbo",
                        principalTable: "SystemUser",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "WorkflowTempInfo",
                schema: "dbo",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    DataRowId = table.Column<string>(type: "nvarchar(450)", nullable: false),
                    WorkflowProcessTemplateId = table.Column<long>(type: "bigint", nullable: false),
                    WorkflowInfoId = table.Column<long>(type: "bigint", nullable: false),
                    RowId = table.Column<string>(type: "nvarchar(36)", maxLength: 36, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_WorkflowTempInfo", x => x.Id);
                    table.ForeignKey(
                        name: "FK_WorkflowTempInfo_WorkflowInfo_WorkflowInfoId",
                        column: x => x.WorkflowInfoId,
                        principalSchema: "dbo",
                        principalTable: "WorkflowInfo",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_WorkflowTempInfo_WorkflowProcessTemplate_WorkflowProcessTemplateId",
                        column: x => x.WorkflowProcessTemplateId,
                        principalSchema: "dbo",
                        principalTable: "WorkflowProcessTemplate",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_WorkflowStepData_RowId",
                schema: "dbo",
                table: "WorkflowStepData",
                column: "RowId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_WorkflowStep_RowId",
                schema: "dbo",
                table: "WorkflowStep",
                column: "RowId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_WorkflowRecipient_RowId",
                schema: "dbo",
                table: "WorkflowRecipient",
                column: "RowId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_WorkflowMessageCategory_RowId",
                schema: "dbo",
                table: "WorkflowMessageCategory",
                column: "RowId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_WorkflowMessage_RowId",
                schema: "dbo",
                table: "WorkflowMessage",
                column: "RowId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_WorkflowInfo_RowId",
                schema: "dbo",
                table: "WorkflowInfo",
                column: "RowId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_WorkflowInfo_WorkflowProcessTemplateId",
                schema: "dbo",
                table: "WorkflowInfo",
                column: "WorkflowProcessTemplateId");

            migrationBuilder.CreateIndex(
                name: "IX_SystemTranslate_RowId",
                schema: "dbo",
                table: "SystemTranslate",
                column: "RowId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_SystemSubModule_RowId",
                schema: "dbo",
                table: "SystemSubModule",
                column: "RowId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_SystemSecurityUserPermissionType_RowId",
                schema: "dbo",
                table: "SystemSecurityUserPermissionType",
                column: "RowId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_SystemSecurityUserPermissions_RowId",
                schema: "dbo",
                table: "SystemSecurityUserPermissions",
                column: "RowId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_SystemSecurityRoutes_RowId",
                schema: "dbo",
                table: "SystemSecurityRoutes",
                column: "RowId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_SystemSecurityRolePermissionType_RowId",
                schema: "dbo",
                table: "SystemSecurityRolePermissionType",
                column: "RowId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_SystemSecurityRolePermissions_RowId",
                schema: "dbo",
                table: "SystemSecurityRolePermissions",
                column: "RowId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_SystemModule_RowId",
                schema: "dbo",
                table: "SystemModule",
                column: "RowId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_SystemModelProperties_RowId",
                schema: "dbo",
                table: "SystemModelProperties",
                column: "RowId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_SystemModel_RowId",
                schema: "dbo",
                table: "SystemModel",
                column: "RowId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_SystemMailReceiver_RowId",
                schema: "dbo",
                table: "SystemMailReceiver",
                column: "RowId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_SystemMail_RowId",
                schema: "dbo",
                table: "SystemMail",
                column: "RowId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_SystemLoginSlider_RowId",
                schema: "dbo",
                table: "SystemLoginSlider",
                column: "RowId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_SystemLanguage_RowId",
                schema: "dbo",
                table: "SystemLanguage",
                column: "RowId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_SystemHelp_RowId",
                schema: "dbo",
                table: "SystemHelp",
                column: "RowId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_SystemFunction_RowId",
                schema: "dbo",
                table: "SystemFunction",
                column: "RowId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_SystemEnumValues_RowId",
                schema: "dbo",
                table: "SystemEnumValues",
                column: "RowId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_SystemEnum_RowId",
                schema: "dbo",
                table: "SystemEnum",
                column: "RowId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_SystemCompanySmsTemplate_RowId",
                schema: "dbo",
                table: "SystemCompanySmsTemplate",
                column: "RowId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_SystemCompanySmsSetting_RowId",
                schema: "dbo",
                table: "SystemCompanySmsSetting",
                column: "RowId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_SystemCompanyMailSetting_RowId",
                schema: "dbo",
                table: "SystemCompanyMailSetting",
                column: "RowId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_SystemColumn_RowId",
                schema: "dbo",
                table: "SystemColumn",
                column: "RowId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_SystemAttachment_RowId",
                schema: "dbo",
                table: "SystemAttachment",
                column: "RowId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_SupportTicketingType_RowId",
                schema: "dbo",
                table: "SupportTicketingType",
                column: "RowId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_SupportTicketingSupporterAccess_RowId",
                schema: "dbo",
                table: "SupportTicketingSupporterAccess",
                column: "RowId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_SupportTicketingSupporter_RowId",
                schema: "dbo",
                table: "SupportTicketingSupporter",
                column: "RowId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_SupportTicketingRoom_RowId",
                schema: "dbo",
                table: "SupportTicketingRoom",
                column: "RowId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_SupportTicketingMessage_RowId",
                schema: "dbo",
                table: "SupportTicketingMessage",
                column: "RowId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_SchedulerPlan_RowId",
                schema: "dbo",
                table: "SchedulerPlan",
                column: "RowId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_SchedulerActionPlan_RowId",
                schema: "dbo",
                table: "SchedulerActionPlan",
                column: "RowId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_SchedulerAction_RowId",
                schema: "dbo",
                table: "SchedulerAction",
                column: "RowId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_NavigationMapType_RowId",
                schema: "dbo",
                table: "NavigationMapType",
                column: "RowId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_NavigationMapIconGallery_RowId",
                schema: "dbo",
                table: "NavigationMapIconGallery",
                column: "RowId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_NavigationMap_RowId",
                schema: "dbo",
                table: "NavigationMap",
                column: "RowId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_MessageUsersStatuses_RowId",
                schema: "dbo",
                table: "MessageUsersStatuses",
                column: "RowId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_MessageRoomUser_RowId",
                schema: "dbo",
                table: "MessageRoomUser",
                column: "RowId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_MessageRoom_RowId",
                schema: "dbo",
                table: "MessageRoom",
                column: "RowId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_MessageRecipient_RowId",
                schema: "dbo",
                table: "MessageRecipient",
                column: "RowId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_MessageGroup_RowId",
                schema: "dbo",
                table: "MessageGroup",
                column: "RowId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Message_RowId",
                schema: "dbo",
                table: "Message",
                column: "RowId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_WorkflowProcessTemplate_CreatorId",
                schema: "dbo",
                table: "WorkflowProcessTemplate",
                column: "CreatorId");

            migrationBuilder.CreateIndex(
                name: "IX_WorkflowProcessTemplate_ModifierUserId",
                schema: "dbo",
                table: "WorkflowProcessTemplate",
                column: "ModifierUserId");

            migrationBuilder.CreateIndex(
                name: "IX_WorkflowProcessTemplate_RowId",
                schema: "dbo",
                table: "WorkflowProcessTemplate",
                column: "RowId",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_WorkflowTempInfo_DataRowId_WorkflowInfoId",
                schema: "dbo",
                table: "WorkflowTempInfo",
                columns: new[] { "DataRowId", "WorkflowInfoId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_WorkflowTempInfo_DataRowId_WorkflowProcessTemplateId",
                schema: "dbo",
                table: "WorkflowTempInfo",
                columns: new[] { "DataRowId", "WorkflowProcessTemplateId" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_WorkflowTempInfo_RowId",
                schema: "dbo",
                table: "WorkflowTempInfo",
                column: "RowId",
                unique: true);

            //migrationBuilder.CreateIndex(
            //    name: "IX_WorkflowTempInfo_WorkflowInfoId",
            //    schema: "dbo",
            //    table: "WorkflowTempInfo",
            //    column: "WorkflowInfoId",
            //    unique: true);

            //migrationBuilder.CreateIndex(
            //    name: "IX_WorkflowTempInfo_WorkflowProcessTemplateId",
            //    schema: "dbo",
            //    table: "WorkflowTempInfo",
            //    column: "WorkflowProcessTemplateId",
            //    unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_WorkflowInfo_WorkflowProcessTemplate_WorkflowProcessTemplateId",
                schema: "dbo",
                table: "WorkflowInfo",
                column: "WorkflowProcessTemplateId",
                principalSchema: "dbo",
                principalTable: "WorkflowProcessTemplate",
                principalColumn: "Id");
        }

        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_WorkflowInfo_WorkflowProcessTemplate_WorkflowProcessTemplateId",
                schema: "dbo",
                table: "WorkflowInfo");

            migrationBuilder.DropTable(
                name: "WorkflowTempInfo",
                schema: "dbo");

            migrationBuilder.DropTable(
                name: "WorkflowProcessTemplate",
                schema: "dbo");

            migrationBuilder.DropIndex(
                name: "IX_WorkflowStepData_RowId",
                schema: "dbo",
                table: "WorkflowStepData");

            migrationBuilder.DropIndex(
                name: "IX_WorkflowStep_RowId",
                schema: "dbo",
                table: "WorkflowStep");

            migrationBuilder.DropIndex(
                name: "IX_WorkflowRecipient_RowId",
                schema: "dbo",
                table: "WorkflowRecipient");

            migrationBuilder.DropIndex(
                name: "IX_WorkflowMessageCategory_RowId",
                schema: "dbo",
                table: "WorkflowMessageCategory");

            migrationBuilder.DropIndex(
                name: "IX_WorkflowMessage_RowId",
                schema: "dbo",
                table: "WorkflowMessage");

            migrationBuilder.DropIndex(
                name: "IX_WorkflowInfo_RowId",
                schema: "dbo",
                table: "WorkflowInfo");

            migrationBuilder.DropIndex(
                name: "IX_WorkflowInfo_WorkflowProcessTemplateId",
                schema: "dbo",
                table: "WorkflowInfo");

            migrationBuilder.DropIndex(
                name: "IX_SystemTranslate_RowId",
                schema: "dbo",
                table: "SystemTranslate");

            migrationBuilder.DropIndex(
                name: "IX_SystemSubModule_RowId",
                schema: "dbo",
                table: "SystemSubModule");

            migrationBuilder.DropIndex(
                name: "IX_SystemSecurityUserPermissionType_RowId",
                schema: "dbo",
                table: "SystemSecurityUserPermissionType");

            migrationBuilder.DropIndex(
                name: "IX_SystemSecurityUserPermissions_RowId",
                schema: "dbo",
                table: "SystemSecurityUserPermissions");

            migrationBuilder.DropIndex(
                name: "IX_SystemSecurityRoutes_RowId",
                schema: "dbo",
                table: "SystemSecurityRoutes");

            migrationBuilder.DropIndex(
                name: "IX_SystemSecurityRolePermissionType_RowId",
                schema: "dbo",
                table: "SystemSecurityRolePermissionType");

            migrationBuilder.DropIndex(
                name: "IX_SystemSecurityRolePermissions_RowId",
                schema: "dbo",
                table: "SystemSecurityRolePermissions");

            migrationBuilder.DropIndex(
                name: "IX_SystemModule_RowId",
                schema: "dbo",
                table: "SystemModule");

            migrationBuilder.DropIndex(
                name: "IX_SystemModelProperties_RowId",
                schema: "dbo",
                table: "SystemModelProperties");

            migrationBuilder.DropIndex(
                name: "IX_SystemModel_RowId",
                schema: "dbo",
                table: "SystemModel");

            migrationBuilder.DropIndex(
                name: "IX_SystemMailReceiver_RowId",
                schema: "dbo",
                table: "SystemMailReceiver");

            migrationBuilder.DropIndex(
                name: "IX_SystemMail_RowId",
                schema: "dbo",
                table: "SystemMail");

            migrationBuilder.DropIndex(
                name: "IX_SystemLoginSlider_RowId",
                schema: "dbo",
                table: "SystemLoginSlider");

            migrationBuilder.DropIndex(
                name: "IX_SystemLanguage_RowId",
                schema: "dbo",
                table: "SystemLanguage");

            migrationBuilder.DropIndex(
                name: "IX_SystemHelp_RowId",
                schema: "dbo",
                table: "SystemHelp");

            migrationBuilder.DropIndex(
                name: "IX_SystemFunction_RowId",
                schema: "dbo",
                table: "SystemFunction");

            migrationBuilder.DropIndex(
                name: "IX_SystemEnumValues_RowId",
                schema: "dbo",
                table: "SystemEnumValues");

            migrationBuilder.DropIndex(
                name: "IX_SystemEnum_RowId",
                schema: "dbo",
                table: "SystemEnum");

            migrationBuilder.DropIndex(
                name: "IX_SystemCompanySmsTemplate_RowId",
                schema: "dbo",
                table: "SystemCompanySmsTemplate");

            migrationBuilder.DropIndex(
                name: "IX_SystemCompanySmsSetting_RowId",
                schema: "dbo",
                table: "SystemCompanySmsSetting");

            migrationBuilder.DropIndex(
                name: "IX_SystemCompanyMailSetting_RowId",
                schema: "dbo",
                table: "SystemCompanyMailSetting");

            migrationBuilder.DropIndex(
                name: "IX_SystemColumn_RowId",
                schema: "dbo",
                table: "SystemColumn");

            migrationBuilder.DropIndex(
                name: "IX_SystemAttachment_RowId",
                schema: "dbo",
                table: "SystemAttachment");

            migrationBuilder.DropIndex(
                name: "IX_SupportTicketingType_RowId",
                schema: "dbo",
                table: "SupportTicketingType");

            migrationBuilder.DropIndex(
                name: "IX_SupportTicketingSupporterAccess_RowId",
                schema: "dbo",
                table: "SupportTicketingSupporterAccess");

            migrationBuilder.DropIndex(
                name: "IX_SupportTicketingSupporter_RowId",
                schema: "dbo",
                table: "SupportTicketingSupporter");

            migrationBuilder.DropIndex(
                name: "IX_SupportTicketingRoom_RowId",
                schema: "dbo",
                table: "SupportTicketingRoom");

            migrationBuilder.DropIndex(
                name: "IX_SupportTicketingMessage_RowId",
                schema: "dbo",
                table: "SupportTicketingMessage");

            migrationBuilder.DropIndex(
                name: "IX_SchedulerPlan_RowId",
                schema: "dbo",
                table: "SchedulerPlan");

            migrationBuilder.DropIndex(
                name: "IX_SchedulerActionPlan_RowId",
                schema: "dbo",
                table: "SchedulerActionPlan");

            migrationBuilder.DropIndex(
                name: "IX_SchedulerAction_RowId",
                schema: "dbo",
                table: "SchedulerAction");

            migrationBuilder.DropIndex(
                name: "IX_NavigationMapType_RowId",
                schema: "dbo",
                table: "NavigationMapType");

            migrationBuilder.DropIndex(
                name: "IX_NavigationMapIconGallery_RowId",
                schema: "dbo",
                table: "NavigationMapIconGallery");

            migrationBuilder.DropIndex(
                name: "IX_NavigationMap_RowId",
                schema: "dbo",
                table: "NavigationMap");

            migrationBuilder.DropIndex(
                name: "IX_MessageUsersStatuses_RowId",
                schema: "dbo",
                table: "MessageUsersStatuses");

            migrationBuilder.DropIndex(
                name: "IX_MessageRoomUser_RowId",
                schema: "dbo",
                table: "MessageRoomUser");

            migrationBuilder.DropIndex(
                name: "IX_MessageRoom_RowId",
                schema: "dbo",
                table: "MessageRoom");

            migrationBuilder.DropIndex(
                name: "IX_MessageRecipient_RowId",
                schema: "dbo",
                table: "MessageRecipient");

            migrationBuilder.DropIndex(
                name: "IX_MessageGroup_RowId",
                schema: "dbo",
                table: "MessageGroup");

            migrationBuilder.DropIndex(
                name: "IX_Message_RowId",
                schema: "dbo",
                table: "Message");

            migrationBuilder.DropColumn(
                name: "IsClosed",
                schema: "dbo",
                table: "WorkflowInfo");

            migrationBuilder.RenameColumn(
                name: "WorkflowProcessTemplateId",
                schema: "dbo",
                table: "WorkflowInfo",
                newName: "Sequence");

            migrationBuilder.AlterColumn<string>(
                name: "RowId",
                schema: "dbo",
                table: "WorkflowStepData",
                type: "nvarchar(36)",
                maxLength: 36,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(36)",
                oldMaxLength: 36);

            migrationBuilder.AddColumn<byte[]>(
                name: "RowVersion",
                schema: "dbo",
                table: "WorkflowStepData",
                type: "rowversion",
                rowVersion: true,
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "RowId",
                schema: "dbo",
                table: "WorkflowStep",
                type: "nvarchar(36)",
                maxLength: 36,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(36)",
                oldMaxLength: 36);

            migrationBuilder.AddColumn<byte[]>(
                name: "RowVersion",
                schema: "dbo",
                table: "WorkflowStep",
                type: "rowversion",
                rowVersion: true,
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "RowId",
                schema: "dbo",
                table: "WorkflowRecipient",
                type: "nvarchar(36)",
                maxLength: 36,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(36)",
                oldMaxLength: 36);

            migrationBuilder.AddColumn<byte[]>(
                name: "RowVersion",
                schema: "dbo",
                table: "WorkflowRecipient",
                type: "rowversion",
                rowVersion: true,
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "RowId",
                schema: "dbo",
                table: "WorkflowMessageCategory",
                type: "nvarchar(36)",
                maxLength: 36,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(36)",
                oldMaxLength: 36);

            migrationBuilder.AddColumn<byte[]>(
                name: "RowVersion",
                schema: "dbo",
                table: "WorkflowMessageCategory",
                type: "rowversion",
                rowVersion: true,
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "RowId",
                schema: "dbo",
                table: "WorkflowMessage",
                type: "nvarchar(36)",
                maxLength: 36,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(36)",
                oldMaxLength: 36);

            migrationBuilder.AddColumn<byte[]>(
                name: "RowVersion",
                schema: "dbo",
                table: "WorkflowMessage",
                type: "rowversion",
                rowVersion: true,
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "RowId",
                schema: "dbo",
                table: "WorkflowInfo",
                type: "nvarchar(36)",
                maxLength: 36,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(36)",
                oldMaxLength: 36);

            migrationBuilder.AddColumn<byte[]>(
                name: "RowVersion",
                schema: "dbo",
                table: "WorkflowInfo",
                type: "rowversion",
                rowVersion: true,
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "RowId",
                schema: "dbo",
                table: "SystemTranslate",
                type: "nvarchar(36)",
                maxLength: 36,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(36)",
                oldMaxLength: 36);

            migrationBuilder.AddColumn<byte[]>(
                name: "RowVersion",
                schema: "dbo",
                table: "SystemTranslate",
                type: "rowversion",
                rowVersion: true,
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "RowId",
                schema: "dbo",
                table: "SystemSubModule",
                type: "nvarchar(36)",
                maxLength: 36,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(36)",
                oldMaxLength: 36);

            migrationBuilder.AddColumn<byte[]>(
                name: "RowVersion",
                schema: "dbo",
                table: "SystemSubModule",
                type: "rowversion",
                rowVersion: true,
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "RowId",
                schema: "dbo",
                table: "SystemSecurityUserPermissionType",
                type: "nvarchar(36)",
                maxLength: 36,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(36)",
                oldMaxLength: 36);

            migrationBuilder.AddColumn<byte[]>(
                name: "RowVersion",
                schema: "dbo",
                table: "SystemSecurityUserPermissionType",
                type: "rowversion",
                rowVersion: true,
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "RowId",
                schema: "dbo",
                table: "SystemSecurityUserPermissions",
                type: "nvarchar(36)",
                maxLength: 36,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(36)",
                oldMaxLength: 36);

            migrationBuilder.AddColumn<byte[]>(
                name: "RowVersion",
                schema: "dbo",
                table: "SystemSecurityUserPermissions",
                type: "rowversion",
                rowVersion: true,
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "RowId",
                schema: "dbo",
                table: "SystemSecurityRoutes",
                type: "nvarchar(36)",
                maxLength: 36,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(36)",
                oldMaxLength: 36);

            migrationBuilder.AddColumn<byte[]>(
                name: "RowVersion",
                schema: "dbo",
                table: "SystemSecurityRoutes",
                type: "rowversion",
                rowVersion: true,
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "RowId",
                schema: "dbo",
                table: "SystemSecurityRolePermissionType",
                type: "nvarchar(36)",
                maxLength: 36,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(36)",
                oldMaxLength: 36);

            migrationBuilder.AddColumn<byte[]>(
                name: "RowVersion",
                schema: "dbo",
                table: "SystemSecurityRolePermissionType",
                type: "rowversion",
                rowVersion: true,
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "RowId",
                schema: "dbo",
                table: "SystemSecurityRolePermissions",
                type: "nvarchar(36)",
                maxLength: 36,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(36)",
                oldMaxLength: 36);

            migrationBuilder.AddColumn<byte[]>(
                name: "RowVersion",
                schema: "dbo",
                table: "SystemSecurityRolePermissions",
                type: "rowversion",
                rowVersion: true,
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "RowId",
                schema: "dbo",
                table: "SystemModule",
                type: "nvarchar(36)",
                maxLength: 36,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(36)",
                oldMaxLength: 36);

            migrationBuilder.AddColumn<byte[]>(
                name: "RowVersion",
                schema: "dbo",
                table: "SystemModule",
                type: "rowversion",
                rowVersion: true,
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "RowId",
                schema: "dbo",
                table: "SystemModelSearchDefaults",
                type: "nvarchar(36)",
                maxLength: 36,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(36)",
                oldMaxLength: 36);

            migrationBuilder.AddColumn<byte[]>(
                name: "RowVersion",
                schema: "dbo",
                table: "SystemModelSearchDefaults",
                type: "rowversion",
                rowVersion: true,
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "RowId",
                schema: "dbo",
                table: "SystemModelProperties",
                type: "nvarchar(36)",
                maxLength: 36,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(36)",
                oldMaxLength: 36);

            migrationBuilder.AddColumn<byte[]>(
                name: "RowVersion",
                schema: "dbo",
                table: "SystemModelProperties",
                type: "rowversion",
                rowVersion: true,
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "RowId",
                schema: "dbo",
                table: "SystemModel",
                type: "nvarchar(36)",
                maxLength: 36,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(36)",
                oldMaxLength: 36);

            migrationBuilder.AddColumn<byte[]>(
                name: "RowVersion",
                schema: "dbo",
                table: "SystemModel",
                type: "rowversion",
                rowVersion: true,
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "RowId",
                schema: "dbo",
                table: "SystemMailReceiver",
                type: "nvarchar(36)",
                maxLength: 36,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(36)",
                oldMaxLength: 36);

            migrationBuilder.AddColumn<byte[]>(
                name: "RowVersion",
                schema: "dbo",
                table: "SystemMailReceiver",
                type: "rowversion",
                rowVersion: true,
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "RowId",
                schema: "dbo",
                table: "SystemMail",
                type: "nvarchar(36)",
                maxLength: 36,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(36)",
                oldMaxLength: 36);

            migrationBuilder.AddColumn<byte[]>(
                name: "RowVersion",
                schema: "dbo",
                table: "SystemMail",
                type: "rowversion",
                rowVersion: true,
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "RowId",
                schema: "dbo",
                table: "SystemLoginSlider",
                type: "nvarchar(36)",
                maxLength: 36,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(36)",
                oldMaxLength: 36);

            migrationBuilder.AddColumn<byte[]>(
                name: "RowVersion",
                schema: "dbo",
                table: "SystemLoginSlider",
                type: "rowversion",
                rowVersion: true,
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "RowId",
                schema: "dbo",
                table: "SystemLanguage",
                type: "nvarchar(36)",
                maxLength: 36,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(36)",
                oldMaxLength: 36);

            migrationBuilder.AddColumn<byte[]>(
                name: "RowVersion",
                schema: "dbo",
                table: "SystemLanguage",
                type: "rowversion",
                rowVersion: true,
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "RowId",
                schema: "dbo",
                table: "SystemHelp",
                type: "nvarchar(36)",
                maxLength: 36,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(36)",
                oldMaxLength: 36);

            migrationBuilder.AddColumn<byte[]>(
                name: "RowVersion",
                schema: "dbo",
                table: "SystemHelp",
                type: "rowversion",
                rowVersion: true,
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "RowId",
                schema: "dbo",
                table: "SystemFunction",
                type: "nvarchar(36)",
                maxLength: 36,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(36)",
                oldMaxLength: 36);

            migrationBuilder.AddColumn<byte[]>(
                name: "RowVersion",
                schema: "dbo",
                table: "SystemFunction",
                type: "rowversion",
                rowVersion: true,
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "RowId",
                schema: "dbo",
                table: "SystemEnumValues",
                type: "nvarchar(36)",
                maxLength: 36,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(36)",
                oldMaxLength: 36);

            migrationBuilder.AddColumn<byte[]>(
                name: "RowVersion",
                schema: "dbo",
                table: "SystemEnumValues",
                type: "rowversion",
                rowVersion: true,
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "RowId",
                schema: "dbo",
                table: "SystemEnum",
                type: "nvarchar(36)",
                maxLength: 36,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(36)",
                oldMaxLength: 36);

            migrationBuilder.AddColumn<byte[]>(
                name: "RowVersion",
                schema: "dbo",
                table: "SystemEnum",
                type: "rowversion",
                rowVersion: true,
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "RowId",
                schema: "dbo",
                table: "SystemCompanySmsTemplate",
                type: "nvarchar(36)",
                maxLength: 36,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(36)",
                oldMaxLength: 36);

            migrationBuilder.AddColumn<byte[]>(
                name: "RowVersion",
                schema: "dbo",
                table: "SystemCompanySmsTemplate",
                type: "rowversion",
                rowVersion: true,
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "RowId",
                schema: "dbo",
                table: "SystemCompanySmsSetting",
                type: "nvarchar(36)",
                maxLength: 36,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(36)",
                oldMaxLength: 36);

            migrationBuilder.AddColumn<byte[]>(
                name: "RowVersion",
                schema: "dbo",
                table: "SystemCompanySmsSetting",
                type: "rowversion",
                rowVersion: true,
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "RowId",
                schema: "dbo",
                table: "SystemCompanyMailSetting",
                type: "nvarchar(36)",
                maxLength: 36,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(36)",
                oldMaxLength: 36);

            migrationBuilder.AddColumn<byte[]>(
                name: "RowVersion",
                schema: "dbo",
                table: "SystemCompanyMailSetting",
                type: "rowversion",
                rowVersion: true,
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "RowId",
                schema: "dbo",
                table: "SystemCompany",
                type: "nvarchar(36)",
                maxLength: 36,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(36)",
                oldMaxLength: 36);

            migrationBuilder.AddColumn<byte[]>(
                name: "RowVersion",
                schema: "dbo",
                table: "SystemCompany",
                type: "rowversion",
                rowVersion: true,
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "RowId",
                schema: "dbo",
                table: "SystemColumn",
                type: "nvarchar(36)",
                maxLength: 36,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(36)",
                oldMaxLength: 36);

            migrationBuilder.AddColumn<byte[]>(
                name: "RowVersion",
                schema: "dbo",
                table: "SystemColumn",
                type: "rowversion",
                rowVersion: true,
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "RowId",
                schema: "dbo",
                table: "SystemAttachment",
                type: "nvarchar(36)",
                maxLength: 36,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(36)",
                oldMaxLength: 36);

            migrationBuilder.AddColumn<byte[]>(
                name: "RowVersion",
                schema: "dbo",
                table: "SystemAttachment",
                type: "rowversion",
                rowVersion: true,
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "RowId",
                schema: "dbo",
                table: "SupportTicketingType",
                type: "nvarchar(36)",
                maxLength: 36,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(36)",
                oldMaxLength: 36);

            migrationBuilder.AddColumn<byte[]>(
                name: "RowVersion",
                schema: "dbo",
                table: "SupportTicketingType",
                type: "rowversion",
                rowVersion: true,
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "RowId",
                schema: "dbo",
                table: "SupportTicketingSupporterAccess",
                type: "nvarchar(36)",
                maxLength: 36,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(36)",
                oldMaxLength: 36);

            migrationBuilder.AddColumn<byte[]>(
                name: "RowVersion",
                schema: "dbo",
                table: "SupportTicketingSupporterAccess",
                type: "rowversion",
                rowVersion: true,
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "RowId",
                schema: "dbo",
                table: "SupportTicketingSupporter",
                type: "nvarchar(36)",
                maxLength: 36,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(36)",
                oldMaxLength: 36);

            migrationBuilder.AddColumn<byte[]>(
                name: "RowVersion",
                schema: "dbo",
                table: "SupportTicketingSupporter",
                type: "rowversion",
                rowVersion: true,
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "RowId",
                schema: "dbo",
                table: "SupportTicketingRoom",
                type: "nvarchar(36)",
                maxLength: 36,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(36)",
                oldMaxLength: 36);

            migrationBuilder.AddColumn<byte[]>(
                name: "RowVersion",
                schema: "dbo",
                table: "SupportTicketingRoom",
                type: "rowversion",
                rowVersion: true,
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "RowId",
                schema: "dbo",
                table: "SupportTicketingMessage",
                type: "nvarchar(36)",
                maxLength: 36,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(36)",
                oldMaxLength: 36);

            migrationBuilder.AddColumn<byte[]>(
                name: "RowVersion",
                schema: "dbo",
                table: "SupportTicketingMessage",
                type: "rowversion",
                rowVersion: true,
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "RowId",
                schema: "dbo",
                table: "SchedulerPlan",
                type: "nvarchar(36)",
                maxLength: 36,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(36)",
                oldMaxLength: 36);

            migrationBuilder.AddColumn<byte[]>(
                name: "RowVersion",
                schema: "dbo",
                table: "SchedulerPlan",
                type: "rowversion",
                rowVersion: true,
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "RowId",
                schema: "dbo",
                table: "SchedulerActionPlan",
                type: "nvarchar(36)",
                maxLength: 36,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(36)",
                oldMaxLength: 36);

            migrationBuilder.AddColumn<byte[]>(
                name: "RowVersion",
                schema: "dbo",
                table: "SchedulerActionPlan",
                type: "rowversion",
                rowVersion: true,
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "RowId",
                schema: "dbo",
                table: "SchedulerAction",
                type: "nvarchar(36)",
                maxLength: 36,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(36)",
                oldMaxLength: 36);

            migrationBuilder.AddColumn<byte[]>(
                name: "RowVersion",
                schema: "dbo",
                table: "SchedulerAction",
                type: "rowversion",
                rowVersion: true,
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "RowId",
                schema: "dbo",
                table: "NavigationMapType",
                type: "nvarchar(36)",
                maxLength: 36,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(36)",
                oldMaxLength: 36);

            migrationBuilder.AddColumn<byte[]>(
                name: "RowVersion",
                schema: "dbo",
                table: "NavigationMapType",
                type: "rowversion",
                rowVersion: true,
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "RowId",
                schema: "dbo",
                table: "NavigationMapIconGallery",
                type: "nvarchar(36)",
                maxLength: 36,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(36)",
                oldMaxLength: 36);

            migrationBuilder.AddColumn<byte[]>(
                name: "RowVersion",
                schema: "dbo",
                table: "NavigationMapIconGallery",
                type: "rowversion",
                rowVersion: true,
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "RowId",
                schema: "dbo",
                table: "NavigationMap",
                type: "nvarchar(36)",
                maxLength: 36,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(36)",
                oldMaxLength: 36);

            migrationBuilder.AddColumn<byte[]>(
                name: "RowVersion",
                schema: "dbo",
                table: "NavigationMap",
                type: "rowversion",
                rowVersion: true,
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "RowId",
                schema: "dbo",
                table: "MessageUsersStatuses",
                type: "nvarchar(36)",
                maxLength: 36,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(36)",
                oldMaxLength: 36);

            migrationBuilder.AddColumn<byte[]>(
                name: "RowVersion",
                schema: "dbo",
                table: "MessageUsersStatuses",
                type: "rowversion",
                rowVersion: true,
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "RowId",
                schema: "dbo",
                table: "MessageRoomUser",
                type: "nvarchar(36)",
                maxLength: 36,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(36)",
                oldMaxLength: 36);

            migrationBuilder.AddColumn<byte[]>(
                name: "RowVersion",
                schema: "dbo",
                table: "MessageRoomUser",
                type: "rowversion",
                rowVersion: true,
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "RowId",
                schema: "dbo",
                table: "MessageRoom",
                type: "nvarchar(36)",
                maxLength: 36,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(36)",
                oldMaxLength: 36);

            migrationBuilder.AddColumn<byte[]>(
                name: "RowVersion",
                schema: "dbo",
                table: "MessageRoom",
                type: "rowversion",
                rowVersion: true,
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "RowId",
                schema: "dbo",
                table: "MessageRecipient",
                type: "nvarchar(36)",
                maxLength: 36,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(36)",
                oldMaxLength: 36);

            migrationBuilder.AddColumn<byte[]>(
                name: "RowVersion",
                schema: "dbo",
                table: "MessageRecipient",
                type: "rowversion",
                rowVersion: true,
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "RowId",
                schema: "dbo",
                table: "MessageGroup",
                type: "nvarchar(36)",
                maxLength: 36,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(36)",
                oldMaxLength: 36);

            migrationBuilder.AddColumn<byte[]>(
                name: "RowVersion",
                schema: "dbo",
                table: "MessageGroup",
                type: "rowversion",
                rowVersion: true,
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "RowId",
                schema: "dbo",
                table: "Message",
                type: "nvarchar(36)",
                maxLength: 36,
                nullable: true,
                oldClrType: typeof(string),
                oldType: "nvarchar(36)",
                oldMaxLength: 36);

            migrationBuilder.AddColumn<byte[]>(
                name: "RowVersion",
                schema: "dbo",
                table: "Message",
                type: "rowversion",
                rowVersion: true,
                nullable: true);

            migrationBuilder.CreateIndex(
                name: "IX_WorkflowStepData_RowId",
                schema: "dbo",
                table: "WorkflowStepData",
                column: "RowId");

            migrationBuilder.CreateIndex(
                name: "IX_WorkflowStep_RowId",
                schema: "dbo",
                table: "WorkflowStep",
                column: "RowId");

            migrationBuilder.CreateIndex(
                name: "IX_WorkflowRecipient_RowId",
                schema: "dbo",
                table: "WorkflowRecipient",
                column: "RowId");

            migrationBuilder.CreateIndex(
                name: "IX_WorkflowMessageCategory_RowId",
                schema: "dbo",
                table: "WorkflowMessageCategory",
                column: "RowId");

            migrationBuilder.CreateIndex(
                name: "IX_WorkflowMessage_RowId",
                schema: "dbo",
                table: "WorkflowMessage",
                column: "RowId");

            migrationBuilder.CreateIndex(
                name: "IX_WorkflowInfo_RowId",
                schema: "dbo",
                table: "WorkflowInfo",
                column: "RowId");

            migrationBuilder.CreateIndex(
                name: "IX_SystemTranslate_RowId",
                schema: "dbo",
                table: "SystemTranslate",
                column: "RowId");

            migrationBuilder.CreateIndex(
                name: "IX_SystemSubModule_RowId",
                schema: "dbo",
                table: "SystemSubModule",
                column: "RowId");

            migrationBuilder.CreateIndex(
                name: "IX_SystemSecurityUserPermissionType_RowId",
                schema: "dbo",
                table: "SystemSecurityUserPermissionType",
                column: "RowId");

            migrationBuilder.CreateIndex(
                name: "IX_SystemSecurityUserPermissions_RowId",
                schema: "dbo",
                table: "SystemSecurityUserPermissions",
                column: "RowId");

            migrationBuilder.CreateIndex(
                name: "IX_SystemSecurityRoutes_RowId",
                schema: "dbo",
                table: "SystemSecurityRoutes",
                column: "RowId");

            migrationBuilder.CreateIndex(
                name: "IX_SystemSecurityRolePermissionType_RowId",
                schema: "dbo",
                table: "SystemSecurityRolePermissionType",
                column: "RowId");

            migrationBuilder.CreateIndex(
                name: "IX_SystemSecurityRolePermissions_RowId",
                schema: "dbo",
                table: "SystemSecurityRolePermissions",
                column: "RowId");

            migrationBuilder.CreateIndex(
                name: "IX_SystemModule_RowId",
                schema: "dbo",
                table: "SystemModule",
                column: "RowId");

            migrationBuilder.CreateIndex(
                name: "IX_SystemModelProperties_RowId",
                schema: "dbo",
                table: "SystemModelProperties",
                column: "RowId");

            migrationBuilder.CreateIndex(
                name: "IX_SystemModel_RowId",
                schema: "dbo",
                table: "SystemModel",
                column: "RowId");

            migrationBuilder.CreateIndex(
                name: "IX_SystemMailReceiver_RowId",
                schema: "dbo",
                table: "SystemMailReceiver",
                column: "RowId");

            migrationBuilder.CreateIndex(
                name: "IX_SystemMail_RowId",
                schema: "dbo",
                table: "SystemMail",
                column: "RowId");

            migrationBuilder.CreateIndex(
                name: "IX_SystemLoginSlider_RowId",
                schema: "dbo",
                table: "SystemLoginSlider",
                column: "RowId");

            migrationBuilder.CreateIndex(
                name: "IX_SystemLanguage_RowId",
                schema: "dbo",
                table: "SystemLanguage",
                column: "RowId");

            migrationBuilder.CreateIndex(
                name: "IX_SystemHelp_RowId",
                schema: "dbo",
                table: "SystemHelp",
                column: "RowId");

            migrationBuilder.CreateIndex(
                name: "IX_SystemFunction_RowId",
                schema: "dbo",
                table: "SystemFunction",
                column: "RowId");

            migrationBuilder.CreateIndex(
                name: "IX_SystemEnumValues_RowId",
                schema: "dbo",
                table: "SystemEnumValues",
                column: "RowId");

            migrationBuilder.CreateIndex(
                name: "IX_SystemEnum_RowId",
                schema: "dbo",
                table: "SystemEnum",
                column: "RowId");

            migrationBuilder.CreateIndex(
                name: "IX_SystemCompanySmsTemplate_RowId",
                schema: "dbo",
                table: "SystemCompanySmsTemplate",
                column: "RowId");

            migrationBuilder.CreateIndex(
                name: "IX_SystemCompanySmsSetting_RowId",
                schema: "dbo",
                table: "SystemCompanySmsSetting",
                column: "RowId");

            migrationBuilder.CreateIndex(
                name: "IX_SystemCompanyMailSetting_RowId",
                schema: "dbo",
                table: "SystemCompanyMailSetting",
                column: "RowId");

            migrationBuilder.CreateIndex(
                name: "IX_SystemColumn_RowId",
                schema: "dbo",
                table: "SystemColumn",
                column: "RowId");

            migrationBuilder.CreateIndex(
                name: "IX_SystemAttachment_RowId",
                schema: "dbo",
                table: "SystemAttachment",
                column: "RowId");

            migrationBuilder.CreateIndex(
                name: "IX_SupportTicketingType_RowId",
                schema: "dbo",
                table: "SupportTicketingType",
                column: "RowId");

            migrationBuilder.CreateIndex(
                name: "IX_SupportTicketingSupporterAccess_RowId",
                schema: "dbo",
                table: "SupportTicketingSupporterAccess",
                column: "RowId");

            migrationBuilder.CreateIndex(
                name: "IX_SupportTicketingSupporter_RowId",
                schema: "dbo",
                table: "SupportTicketingSupporter",
                column: "RowId");

            migrationBuilder.CreateIndex(
                name: "IX_SupportTicketingRoom_RowId",
                schema: "dbo",
                table: "SupportTicketingRoom",
                column: "RowId");

            migrationBuilder.CreateIndex(
                name: "IX_SupportTicketingMessage_RowId",
                schema: "dbo",
                table: "SupportTicketingMessage",
                column: "RowId");

            migrationBuilder.CreateIndex(
                name: "IX_SchedulerPlan_RowId",
                schema: "dbo",
                table: "SchedulerPlan",
                column: "RowId");

            migrationBuilder.CreateIndex(
                name: "IX_SchedulerActionPlan_RowId",
                schema: "dbo",
                table: "SchedulerActionPlan",
                column: "RowId");

            migrationBuilder.CreateIndex(
                name: "IX_SchedulerAction_RowId",
                schema: "dbo",
                table: "SchedulerAction",
                column: "RowId");

            migrationBuilder.CreateIndex(
                name: "IX_NavigationMapType_RowId",
                schema: "dbo",
                table: "NavigationMapType",
                column: "RowId");

            migrationBuilder.CreateIndex(
                name: "IX_NavigationMapIconGallery_RowId",
                schema: "dbo",
                table: "NavigationMapIconGallery",
                column: "RowId");

            migrationBuilder.CreateIndex(
                name: "IX_NavigationMap_RowId",
                schema: "dbo",
                table: "NavigationMap",
                column: "RowId");

            migrationBuilder.CreateIndex(
                name: "IX_MessageUsersStatuses_RowId",
                schema: "dbo",
                table: "MessageUsersStatuses",
                column: "RowId");

            migrationBuilder.CreateIndex(
                name: "IX_MessageRoomUser_RowId",
                schema: "dbo",
                table: "MessageRoomUser",
                column: "RowId");

            migrationBuilder.CreateIndex(
                name: "IX_MessageRoom_RowId",
                schema: "dbo",
                table: "MessageRoom",
                column: "RowId");

            migrationBuilder.CreateIndex(
                name: "IX_MessageRecipient_RowId",
                schema: "dbo",
                table: "MessageRecipient",
                column: "RowId");

            migrationBuilder.CreateIndex(
                name: "IX_MessageGroup_RowId",
                schema: "dbo",
                table: "MessageGroup",
                column: "RowId");

            migrationBuilder.CreateIndex(
                name: "IX_Message_RowId",
                schema: "dbo",
                table: "Message",
                column: "RowId");
        }
    }
}
