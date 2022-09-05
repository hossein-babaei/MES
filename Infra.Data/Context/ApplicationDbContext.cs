using MES.Domain.Models;
using MES.Domain.Models.Message;
using MES.Domain.Models.Scheduler;
using MES.Domain.Models.StoredProcedure;
using MES.Domain.Models.System;
using MES.Domain.Models.Workflow;
using MES.Domain.Models.WorkflowProcess;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace MES.Infra.Data.Context
{
    public partial class ApplicationDbContext : IdentityDbContext<ApplicationUser, ApplicationRole, string>
    {
        public ApplicationDbContext()
        {
        }

        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<ApplicationRole> ApplicationRole { get; set; }
        public DbSet<ApplicationUser> ApplicationUser { get; set; }
        public DbSet<SystemLoginSlider> SystemLoginSlider { get; set; }
        public DbSet<Message> Message { get; set; }
        public DbSet<MessageGroup> MessageGroup { get; set; }
        public DbSet<MessageRecipient> MessageRecipient { get; set; }
        public DbSet<MessageRoom> MessageRoom { get; set; }
        public DbSet<MessageRoomUser> MessageRoomUser { get; set; }
        public DbSet<MessageUsersStatus> MessageUsersStatuses { get; set; }
        public DbSet<SystemNavigationMap> NavigationMap { get; set; }
        public DbSet<SystemNavigationMapIconGallery> NavigationMapIconGallery { get; set; }
        public DbSet<SystemNavigationMapType> NavigationMapType { get; set; }
        public DbSet<SchedulerAction> SchedulerAction { get; set; }
        public DbSet<SchedulerActionPlan> SchedulerActionPlan { get; set; }
        public DbSet<SchedulerPlan> SchedulerPlan { get; set; }
        public DbSet<SupportTicketingMessage> SupportTicketingMessage { get; set; }
        public DbSet<SupportTicketingRoom> SupportTicketingRoom { get; set; }
        public DbSet<SupportTicketingSupporter> SupportTicketingSupporter { get; set; }
        public DbSet<SupportTicketingSupporterAccess> SupportTicketingSupporterAccess { get; set; }
        public DbSet<SupportTicketingType> SupportTicketingType { get; set; }
        public DbSet<SystemAttachment> SystemAttachment { get; set; }
        public DbSet<SystemCompany> SystemCompany { get; set; }
        public DbSet<SystemCompanyMailSetting> SystemCompanyMailSetting { get; set; }
        public DbSet<SystemCompanySmsSetting> SystemCompanySmsSetting { get; set; }
        public DbSet<SystemCompanySmsTemplate> SystemCompanySmsTemplate { get; set; }
        public DbSet<SystemDatabaseView> SystemDatabaseView { get; set; }
        public DbSet<SystemHelp> SystemHelp { get; set; }
        public DbSet<SystemLanguage> SystemLanguage { get; set; }
        public DbSet<SystemMail> SystemMail { get; set; }
        public DbSet<SystemMailReceivers> SystemMailReceiver { get; set; }
        public DbSet<SystemModel> SystemModel { get; set; }
        public DbSet<SystemModelProperty> SystemModelProperties { get; set; }
        public DbSet<SystemModelRelation> SystemModelRelation { get; set; }
        public DbSet<SystemModelSearchDefault> SystemModelSearchDefaults { get; set; }
        public DbSet<SystemModule> SystemModule { get; set; }
        public DbSet<SystemSubModule> SystemSubModule { get; set; }
        public DbSet<SystemColumn> SystemColumn { get; set; }
        public DbSet<SystemEnum> SystemEnum { get; set; }
        public DbSet<SystemEnumValue> SystemEnumValues { get; set; }
        public DbSet<SystemFunction> SystemFunction { get; set; }
        public DbSet<SystemFunctionModel> SystemFunctionModel { get; set; }
        public DbSet<SystemTranslate> SystemTranslate { get; set; }
        public DbSet<SystemRoute> SystemSecurityRoutes { get; set; }
        public DbSet<SystemSearchModel> SystemSearchModel { get; set; }
        public DbSet<SystemSearchModelProperty> SystemSearchModelProperties { get; set; }
        public DbSet<SystemSecurityRolePermission> SystemSecurityRolePermissions { get; set; }
        public DbSet<SystemSecurityRolePermissionType> SystemSecurityRolePermissionType { get; set; }
        public DbSet<SystemSecurityUserPermission> SystemSecurityUserPermissions { get; set; }
        public DbSet<SystemSecurityUserPermissionType> SystemSecurityUserPermissionType { get; set; }
        public DbSet<SystemReport> SystemReport { get; set; }
        public DbSet<SystemReportConnection> SystemReportConnection { get; set; }
        public DbSet<SystemReportDataParameter> SystemReportDataParameter { get; set; }
        public DbSet<SystemReportDataParameterSystemicValue> SystemReportDataParameterSystemicValue { get; set; }
        public DbSet<SystemReportListParameter> SystemReportListParameter { get; set; }
        public DbSet<SystemReportListParameterDetail> SystemReportListParameterDetail { get; set; }
        public DbSet<SystemReportParameter> SystemReportParameter { get; set; }
        public DbSet<SystemReportQueryData> SystemReportQueryData { get; set; }
        public DbSet<WorkflowInfo> WorkflowInfo { get; set; }
        public DbSet<WorkflowMessage> WorkflowMessage { get; set; }
        public DbSet<WorkflowMessageCategory> WorkflowMessageCategory { get; set; }
        public DbSet<WorkflowProcessTemplate> WorkflowProcessTemplate { get; set; }
        public DbSet<WorkflowRecipient> WorkflowRecipient { get; set; }
        public DbSet<WorkflowStep> WorkflowStep { get; set; }
        public DbSet<WorkflowStepData> WorkflowStepData { get; set; }
        public DbSet<WorkflowTempInfo> WorkflowTempInfo { get; set; }

        public DbSet<StoredProcedureMaster> StoredProcedureMaster { get; set; }
        public DbSet<StoredProcedureDetail> StoredProcedureDetail { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.HasDefaultSchema("dbo");


            modelBuilder.Entity<ApplicationUser>().ToTable("SystemUser");
            modelBuilder.Entity<IdentityUserRole<string>>(o =>
            {
                o.Ignore("Discriminator");
                o.ToTable("SystemUserRole");
            });
            modelBuilder.Entity<IdentityUserLogin<string>>().ToTable("SystemUserLogin");
            modelBuilder.Entity<IdentityUserClaim<string>>().ToTable("SystemUserClaim");
            modelBuilder.Entity<ApplicationRole>().ToTable("SystemRole");
            modelBuilder.Entity<IdentityRoleClaim<string>>().ToTable("SystemRoleClaim");
            modelBuilder.Entity<IdentityUserToken<string>>().ToTable("SystemUserToken");


            modelBuilder.Entity<SystemLanguage>().HasData(new SystemLanguage[]
            {
                new SystemLanguage{ Id = 1, IsActive = true, Name = "en-US", DisplayName = "English (United States)", NativeName = "English (United States)", LanguageShortName = "en", RegionShortName = "US", IsSystemic = true, RowId = "409f398b-5efd-4ab2-bd0c-36106b069fa6"},
                new SystemLanguage{ Id = 2, IsActive = true, Name = "fa-IR", DisplayName = "Persian (Iran)", NativeName = "فارسی (ایران)", LanguageShortName = "fa", RegionShortName = "IR", IsSystemic = true, RowId = "3f41223e-8e23-4d04-b2f4-cd109acf7ae8"}
            });

            modelBuilder.Entity<SystemNavigationMapType>().HasData(new SystemNavigationMapType[]
            {
                new SystemNavigationMapType{ Id = 1, Title = "Default", IsSystemic = true, RowId = "072256ca-ff84-4b8f-814e-c5c6f994f19a"}
            });

            modelBuilder.Entity<SystemFunction>().HasOne(i => i.ApplicationUser).WithMany(a => a.SystemFunctions_CreatorId).OnDelete(DeleteBehavior.NoAction);
            modelBuilder.Entity<SystemFunction>().HasOne(i => i.SystemSubModule).WithMany(a => a.SystemFunctions_SubModuleId).OnDelete(DeleteBehavior.NoAction);
            modelBuilder.Entity<SystemColumn>().HasOne(i => i.SystemFunction).WithMany(a => a.SystemColumns_SystemFunctionId).OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<SystemSubModule>().HasOne(i => i.SystemModule).WithMany(a => a.SubModules).OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<SystemMail>().HasOne(i => i.ApplicationUser).WithMany(i => i.SystemMails_SenderUserId).OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<SystemHelp>().HasOne(i => i.SystemTranslate).WithMany(a => a.SystemHelps_SystemTranslateId).OnDelete(DeleteBehavior.NoAction);
            modelBuilder.Entity<SystemHelp>().HasOne(i => i.ApplicationUser).WithMany(a => a.SystemHelps_UserId).OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<SystemTranslate>().HasOne(i => i.SystemLanguage).WithMany(a => a.SystemTranslates_LanguageId).OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<SystemNavigationMap>().HasOne(i => i.NavigationMapType).WithMany(a => a.Navigations_TypeId).OnDelete(DeleteBehavior.NoAction);
            modelBuilder.Entity<SystemNavigationMap>().HasOne(i => i.SystemFunction).WithMany(a => a.NavigationMaps_FunctionId).OnDelete(DeleteBehavior.NoAction);
            modelBuilder.Entity<SystemNavigationMap>().HasOne(i => i.SystemSecurityRoute).WithMany(a => a.SystemNavigationMaps_RouteId).OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<SystemLoginSlider>().HasOne(i => i.SystemLanguage).WithMany(a => a.SystemLoginSlider_LanguageId).OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<Message>().HasOne(i => i.MessageRoom).WithMany(a => a.Messages_MessageRoomId).OnDelete(DeleteBehavior.NoAction);
            modelBuilder.Entity<Message>().HasOne(i => i.ApplicationUser).WithMany(a => a.Messages_SenderId).OnDelete(DeleteBehavior.NoAction);
            modelBuilder.Entity<Message>().HasOne(i => i.ReplyMessage).WithMany().OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<MessageGroup>().HasOne(i => i.ApplicationUser).WithMany(a => a.MessageGroups_OwnerUserId).OnDelete(DeleteBehavior.NoAction);
            modelBuilder.Entity<MessageGroup>().HasOne(i => i.MessageRoom).WithOne(a => a.MessageGroup).OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<MessageRecipient>().HasOne(i => i.ApplicationUser).WithMany(a => a.MessageRecipients_UserId).OnDelete(DeleteBehavior.NoAction);
            modelBuilder.Entity<MessageRecipient>().HasOne(i => i.Message).WithMany(a => a.MessageRecipients_MessageId).OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<MessageRoomUser>().HasOne(i => i.MessageRoom).WithMany(a => a.MessageRoomUsers_MessageRoomId).OnDelete(DeleteBehavior.NoAction);
            modelBuilder.Entity<MessageRoomUser>().HasOne(i => i.ApplicationUser).WithMany(a => a.MessageRoomUsers_UserId).OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<SupportTicketingMessage>().HasOne(i => i.SupportTicketingRoom).WithMany(a => a.SupportTicketingMessages_SupportTicketingRoomId).OnDelete(DeleteBehavior.NoAction);
            modelBuilder.Entity<SupportTicketingMessage>().HasOne(i => i.ApplicationUser).WithMany(a => a.SupportTicketingMessages_SenderId).OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<SupportTicketingRoom>().HasOne(i => i.SupportTicketingType).WithMany(a => a.SupportTicketingRooms_SupportTicketingTypeId).OnDelete(DeleteBehavior.NoAction);
            modelBuilder.Entity<SupportTicketingRoom>().HasOne(i => i.SystemFunction).WithMany(a => a.SupportTicketingRooms_FunctionId).OnDelete(DeleteBehavior.NoAction);
            modelBuilder.Entity<SupportTicketingRoom>().HasOne(i => i.SystemSubModule).WithMany(a => a.SupportTicketingRooms_SubModuleId).OnDelete(DeleteBehavior.NoAction);
            modelBuilder.Entity<SupportTicketingRoom>().HasOne(i => i.Supporter).WithMany(a => a.SupportTicketingRooms_SupporterId).OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<SupportTicketingSupporter>().HasOne(i => i.ApplicationUser).WithMany(a => a.SupportTicketingSupporters_UserId).OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<SupportTicketingSupporterAccess>().HasOne(i => i.SupportTicketingSupporter).WithMany(a => a.SupportTicketingSupporterAccesses_SupporterId).OnDelete(DeleteBehavior.NoAction);
            modelBuilder.Entity<SupportTicketingSupporterAccess>().HasOne(i => i.SystemFunction).WithMany(a => a.SupportTicketingSupporterAccesses_FunctionId).OnDelete(DeleteBehavior.NoAction);
            modelBuilder.Entity<SupportTicketingSupporterAccess>().HasOne(i => i.SystemSubModule).WithMany(a => a.SupportTicketingSupporterAccesses_SubModuleId).OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<SchedulerAction>().HasMany(i => i.SchedulerActionPlans_SchedulerActionId).WithOne(a => a.SchedulerAction).OnDelete(DeleteBehavior.NoAction);
            modelBuilder.Entity<SchedulerAction>().HasOne(i => i.ApplicationUser).WithMany(a => a.SchedulerActions_UserId).OnDelete(DeleteBehavior.NoAction);
            modelBuilder.Entity<SchedulerPlan>().HasMany(i => i.SchedulerActionPlans_SchedulerPlanId).WithOne(a => a.SchedulerPlan).OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<SystemRoute>().HasOne(i => i.SystemFunction).WithMany(a => a.SystemSecurityRoutes_FunctionId).OnDelete(DeleteBehavior.NoAction);
            modelBuilder.Entity<SystemRoute>().HasMany(i => i.WorkflowSteps_RouteId).WithOne(a => a.SystemRoute).OnDelete(DeleteBehavior.SetNull);

            modelBuilder.Entity<SystemFunction>().HasMany(i => i.SystemSecurityRolePermissions_FunctionId).WithOne(a => a.SystemFunction).OnDelete(DeleteBehavior.NoAction);
            modelBuilder.Entity<SystemFunction>().HasMany(i => i.SystemSecurityUserPermissions_FunctionId).WithOne(a => a.SystemFunction).OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<SystemModule>().HasMany(i => i.SystemSecurityRolePermissions_ModuleId).WithOne(a => a.SystemModule).OnDelete(DeleteBehavior.NoAction);
            modelBuilder.Entity<SystemModule>().HasMany(i => i.SystemSecurityUserPermissions_ModuleId).WithOne(a => a.SystemModule).OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<SystemSubModule>().HasMany(i => i.SystemSecurityRolePermissions_SubModuleId).WithOne(a => a.SystemSubModule).OnDelete(DeleteBehavior.NoAction);
            modelBuilder.Entity<SystemSubModule>().HasMany(i => i.SystemSecurityUserPermissions_SubModuleId).WithOne(a => a.SystemSubModule).OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<SystemSecurityRolePermission>().HasOne(i => i.ApplicationRole).WithMany(a => a.SystemSecurityRolePermissions_RoleId).OnDelete(DeleteBehavior.NoAction);
            modelBuilder.Entity<SystemSecurityRolePermission>().HasMany(i => i.Types_RolePermissionId).WithOne(a => a.SystemSecurityRolePermission).OnDelete(DeleteBehavior.NoAction);
            modelBuilder.Entity<SystemSecurityUserPermission>().HasOne(i => i.ApplicationUser).WithMany(a => a.SystemSecurityUserPermissions_UserId).OnDelete(DeleteBehavior.NoAction);
            modelBuilder.Entity<SystemSecurityUserPermission>().HasMany(i => i.Types_UserPermissionId).WithOne(a => a.SystemSecurityUserPermission).OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<SystemModel>().HasMany(i => i.SearchDefaults_SystemModelId).WithOne(a => a.SystemModel).OnDelete(DeleteBehavior.Cascade);
            modelBuilder.Entity<SystemModel>().HasMany(i => i.Properties_SystemModelId).WithOne(a => a.SystemModel).OnDelete(DeleteBehavior.Cascade);
            modelBuilder.Entity<SystemModelSearchDefault>().HasOne(i => i.ApplicationUser).WithMany(a => a.SearchDefaults_UserId).OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<SystemEnum>().HasMany(i => i.SystemEnumValues_EnumId).WithOne(a => a.SystemEnum).OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<WorkflowInfo>().HasOne(i => i.Creator).WithMany(a => a.WorkflowInfo_CreatorId).OnDelete(DeleteBehavior.NoAction);
            modelBuilder.Entity<WorkflowInfo>().HasOne(i => i.Modifier).WithMany(a => a.WorkflowInfo_ModifierId).OnDelete(DeleteBehavior.NoAction);
            modelBuilder.Entity<WorkflowInfo>().HasOne(i => i.WorkflowProcessTemplate).WithMany(a => a.Workflow_WorkFlowProcessTemplateId).OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<WorkflowStep>().HasOne(i => i.Modifier).WithMany(a => a.WorkflowStep_ModifierId).OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<WorkflowProcessTemplate>().HasOne(i => i.Creator).WithMany(a => a.WorkflowProcessTemplate_CreatorId).OnDelete(DeleteBehavior.NoAction);
            modelBuilder.Entity<WorkflowProcessTemplate>().HasOne(i => i.Modifier).WithMany(a => a.WorkflowProcessTemplate_ModifierId).OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<WorkflowRecipient>().HasOne(i => i.WorkflowMessage).WithMany(a => a.Recipients).OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<StoredProcedureMaster>().HasNoKey();
            modelBuilder.Entity<StoredProcedureDetail>().HasNoKey();
            modelBuilder.Entity<StoredProcedureMaster>().Metadata.SetIsTableExcludedFromMigrations(true);
            modelBuilder.Entity<StoredProcedureDetail>().Metadata.SetIsTableExcludedFromMigrations(true);
        }

        protected override void OnConfiguring(DbContextOptionsBuilder builder)
        {
            base.OnConfiguring(builder);
        }
    }
}
