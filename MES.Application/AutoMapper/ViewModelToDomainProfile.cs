using AutoMapper;
using MES.Application.ViewModels.System;
using MES.Application.ViewModels.Workflow;
using MES.Domain.Commands.System.SystemAttachment;
using MES.Domain.Commands.System.SystemColumn;
using MES.Domain.Commands.System.SystemCompany;
using MES.Domain.Commands.System.SystemCompanyMailSetting;
using MES.Domain.Commands.System.SystemCompanySmsSetting;
using MES.Domain.Commands.System.SystemCompanySmsTemplate;
using MES.Domain.Commands.System.SystemEnum;
using MES.Domain.Commands.System.SystemEnumValue;
using MES.Domain.Commands.System.SystemHelp;
using MES.Domain.Commands.System.SystemLanguage;
using MES.Domain.Commands.System.SystemMail;
using MES.Domain.Commands.System.SystemRole;
using MES.Domain.Commands.System.SystemRoute;
using MES.Domain.Commands.System.SystemTranslate;
using MES.Domain.Commands.System.SystemUser;
using MES.Domain.Commands.Workflow.WorkflowInfo;
using MES.Domain.Commands.Workflow.WorkflowMessage;
using MES.Domain.Commands.Workflow.WorkflowMessageCategory;
using MES.Domain.Commands.Workflow.WorkflowRecipient;
using MES.Domain.Commands.Workflow.WorkflowStep;
using MES.Domain.Commands.Workflow.WorkflowStepData;
using MES.Domain.DirectCommands.System.SystemUser;
using MES.Domain.DirectCommands.Workflow.WorkflowMessage;
using MES.Domain.DirectCommands.Workflow.WorkflowStep;
using MES.Domain.Models;
using MES.Domain.Models.System;
using MES.Domain.Models.Workflow;

namespace MES.Application.AutoMapper
{
    public class ViewModelToDomainProfile : Profile
    {
        public ViewModelToDomainProfile()
        {
            CreateMap<SystemAttachmentViewModel, CreateSystemAttachmentCommand>()
                .ConstructUsing(c => new CreateSystemAttachmentCommand(c.Type, c.Name, c.FileName, c.FileExtension, c.FileLocation, c.FileSize, c.VersionNumber, c.RowId));
            CreateMap<SystemAttachmentViewModel, EditSystemAttachmentCommand>()
                .ConstructUsing(c => new EditSystemAttachmentCommand(c.Id, c.Type, c.Name, c.FileName, c.FileExtension, c.FileLocation, c.FileSize, c.VersionNumber, c.IsCheckout, c.UploadedByUserId));
            CreateMap<SystemAttachmentViewModel, DeleteSystemAttachmentCommand>()
                .ConstructUsing(c => new DeleteSystemAttachmentCommand(c.Id));
            CreateMap<CreateSystemAttachmentCommand, SystemAttachment>();
            CreateMap<EditSystemAttachmentCommand, SystemAttachment>();
            CreateMap<DeleteSystemAttachmentCommand, SystemAttachment>();


            CreateMap<SystemCompanyViewModel, CreateSystemCompanyCommand>()
                .ConstructUsing(c => new CreateSystemCompanyCommand(c.Name, c.LanguageId));
            CreateMap<SystemCompanyViewModel, EditSystemCompanyCommand>()
                .ConstructUsing(c => new EditSystemCompanyCommand(c.Id, c.Name, c.LanguageId));
            CreateMap<SystemCompanyViewModel, DeleteSystemCompanyCommand>()
                .ConstructUsing(c => new DeleteSystemCompanyCommand(c.Id));
            CreateMap<CreateSystemCompanyCommand, SystemCompany>();
            CreateMap<EditSystemCompanyCommand, SystemCompany>();
            CreateMap<DeleteSystemCompanyCommand, SystemCompany>();

            CreateMap<SystemRoleViewModel, CreateSystemRoleCommand>()
                .ConstructUsing(c => new CreateSystemRoleCommand(c.Name));
            CreateMap<SystemRoleViewModel, EditSystemRoleCommand>()
                .ConstructUsing(c => new EditSystemRoleCommand(c.Id, c.Name));
            CreateMap<SystemRoleViewModel, DeleteSystemRoleCommand>()
                .ConstructUsing(c => new DeleteSystemRoleCommand(c.Id));
            CreateMap<CreateSystemRoleCommand, ApplicationRole>();
            CreateMap<EditSystemRoleCommand, ApplicationRole>();
            CreateMap<DeleteSystemRoleCommand, ApplicationRole>();

            CreateMap<SystemUserViewModel, CreateSystemUserCommand>()
                .ConstructUsing(c => new CreateSystemUserCommand(c.Password, c.UserName, c.Email, c.EmailConfirmed, c.PhoneNumber, c.PhoneNumberConfirmed, c.Firstname, c.Lastname, c.Avatar, c.AccessibleFromIpAddesses, c.AccessibleFromPcNames, c.ValidFrom, c.ValidTo));
            CreateMap<SystemUserViewModel, EditSystemUserCommand>()
                .ConstructUsing(c => new EditSystemUserCommand(c.Id, c.UserName, c.Email, c.EmailConfirmed, c.PhoneNumber, c.PhoneNumberConfirmed, c.Firstname, c.Lastname, c.Avatar, c.AccessibleFromIpAddesses, c.AccessibleFromPcNames, c.ValidFrom, c.ValidTo));
            CreateMap<SystemUserViewModel, DeleteSystemUserCommand>()
                .ConstructUsing(c => new DeleteSystemUserCommand(c.Id));
            CreateMap<CreateSystemUserCommand, ApplicationUser>();
            CreateMap<EditSystemUserCommand, ApplicationUser>();
            CreateMap<DeleteSystemUserCommand, ApplicationUser>();
            CreateMap<SystemUserListCommand, SystemUserListViewModel>();
            CreateMap<SystemUserRolesCommand, SystemUserRolesViewModel>();


            CreateMap<SystemCompanyMailSettingViewModel, CreateSystemCompanyMailSettingCommand>()
                .ConstructUsing(c => new CreateSystemCompanyMailSettingCommand(c.MailType, c.SmtpDomain, c.SmtpPort, c.MailAddress, c.Username, c.Password, c.DisplayName, c.Ssl, c.SystemCompanyId));
            CreateMap<SystemCompanyMailSettingViewModel, EditSystemCompanyMailSettingCommand>()
                .ConstructUsing(c => new EditSystemCompanyMailSettingCommand(c.Id, c.MailType, c.SmtpDomain, c.SmtpPort, c.MailAddress, c.Username, c.Password, c.DisplayName, c.Ssl, c.SystemCompanyId));
            CreateMap<SystemCompanyMailSettingViewModel, DeleteSystemCompanyMailSettingCommand>()
                .ConstructUsing(c => new DeleteSystemCompanyMailSettingCommand(c.Id));
            CreateMap<CreateSystemCompanyMailSettingCommand, SystemCompanyMailSetting>();
            CreateMap<EditSystemCompanyMailSettingCommand, SystemCompanyMailSetting>();
            CreateMap<DeleteSystemCompanyMailSettingCommand, SystemCompanyMailSetting>();


            CreateMap<SystemCompanySmsSettingViewModel, CreateSystemCompanySmsSettingCommand>()
                .ConstructUsing(c => new CreateSystemCompanySmsSettingCommand(c.ProviderName, c.Username, c.Password, c.IsDefault, c.IsActive, c.SystemCompanyId));
            CreateMap<SystemCompanySmsSettingViewModel, EditSystemCompanySmsSettingCommand>()
                .ConstructUsing(c => new EditSystemCompanySmsSettingCommand(c.Id, c.ProviderName, c.Username, c.Password, c.IsDefault, c.IsActive, c.SystemCompanyId));
            CreateMap<SystemCompanySmsSettingViewModel, DeleteSystemCompanySmsSettingCommand>()
                .ConstructUsing(c => new DeleteSystemCompanySmsSettingCommand(c.Id));
            CreateMap<CreateSystemCompanySmsSettingCommand, SystemCompanySmsSetting>();
            CreateMap<EditSystemCompanySmsSettingCommand, SystemCompanySmsSetting>();
            CreateMap<DeleteSystemCompanySmsSettingCommand, SystemCompanySmsSetting>();


            CreateMap<SystemCompanySmsTemplateViewModel, CreateSystemCompanySmsTemplateCommand>()
                .ConstructUsing(c => new CreateSystemCompanySmsTemplateCommand(c.SmsTemplate, c.IsActive, c.SystemCompanySmsSettingId));
            CreateMap<SystemCompanySmsTemplateViewModel, EditSystemCompanySmsTemplateCommand>()
                .ConstructUsing(c => new EditSystemCompanySmsTemplateCommand(c.Id, c.SmsTemplate, c.IsActive, c.SystemCompanySmsSettingId));
            CreateMap<SystemCompanySmsTemplateViewModel, DeleteSystemCompanySmsTemplateCommand>()
                .ConstructUsing(c => new DeleteSystemCompanySmsTemplateCommand(c.Id));
            CreateMap<CreateSystemCompanySmsTemplateCommand, SystemCompanySmsTemplate>();
            CreateMap<EditSystemCompanySmsTemplateCommand, SystemCompanySmsTemplate>();
            CreateMap<DeleteSystemCompanySmsTemplateCommand, SystemCompanySmsTemplate>();

            CreateMap<SystemColumnViewModel, CreateSystemColumnCommand>()
                .ConstructUsing(c => new CreateSystemColumnCommand(c.Name, c.Type, c.IsDbRequired, c.Length, c.SystemFunctionId));
            CreateMap<SystemColumnViewModel, EditSystemColumnCommand>()
                .ConstructUsing(c => new EditSystemColumnCommand(c.Id, c.Name, c.Type, c.IsDbRequired, c.Length, c.SystemFunctionId));
            CreateMap<SystemColumnViewModel, DeleteSystemColumnCommand>()
                .ConstructUsing(c => new DeleteSystemColumnCommand(c.Id, c.Name, c.Type, c.IsDbRequired, c.Length, c.SystemFunctionId));
            CreateMap<CreateSystemColumnCommand, SystemColumn>();
            CreateMap<EditSystemColumnCommand, SystemColumn>();
            CreateMap<DeleteSystemColumnCommand, SystemColumn>();

            CreateMap<SystemEnumViewModel, CreateSystemEnumCommand>()
                .ConstructUsing(c => new CreateSystemEnumCommand(c.Name));
            CreateMap<SystemEnumViewModel, EditSystemEnumCommand>()
                .ConstructUsing(c => new EditSystemEnumCommand(c.Id, c.Name));
            CreateMap<SystemEnumViewModel, DeleteSystemEnumCommand>()
                .ConstructUsing(c => new DeleteSystemEnumCommand(c.Id, c.Name));
            CreateMap<CreateSystemEnumCommand, SystemEnum>();
            CreateMap<EditSystemEnumCommand, SystemEnum>();
            CreateMap<DeleteSystemEnumCommand, SystemEnum>();

            CreateMap<SystemEnumValueViewModel, CreateSystemEnumValueCommand>()
                .ConstructUsing(c => new CreateSystemEnumValueCommand(c.EnumValName, c.EnumValValue, c.EnumId));
            CreateMap<SystemEnumValueViewModel, EditSystemEnumValueCommand>()
                .ConstructUsing(c => new EditSystemEnumValueCommand(c.Id, c.EnumValName, c.EnumValValue, c.EnumId));
            CreateMap<SystemEnumValueViewModel, DeleteSystemEnumValueCommand>()
                .ConstructUsing(c => new DeleteSystemEnumValueCommand(c.Id, c.EnumValName, c.EnumValValue, c.EnumId));
            CreateMap<CreateSystemEnumValueCommand, SystemEnumValue>();
            CreateMap<EditSystemEnumValueCommand, SystemEnumValue>();
            CreateMap<DeleteSystemEnumValueCommand, SystemEnumValue>();

            CreateMap<SystemMailViewModel, CreateSystemMailCommand>()
                .ConstructUsing(c => new CreateSystemMailCommand(c.Attachment, c.Route, c.Subject, c.MailContent, c.SenderUserId));
            CreateMap<SystemMailViewModel, EditSystemMailCommand>()
                .ConstructUsing(c => new EditSystemMailCommand(c.Id, c.Attachment, c.Route, c.Subject, c.MailContent, c.SenderUserId));
            CreateMap<SystemMailViewModel, DeleteSystemMailCommand>()
                .ConstructUsing(c => new DeleteSystemMailCommand(c.Id));
            CreateMap<CreateSystemMailCommand, SystemMail>();
            CreateMap<EditSystemMailCommand, SystemMail>();
            CreateMap<DeleteSystemMailCommand, SystemMail>();

            CreateMap<CreateSystemHelpCommand, SystemHelp>();
            CreateMap<EditSystemHelpCommand, SystemHelp>();
            CreateMap<DeleteSystemHelpCommand, SystemHelp>();

            CreateMap<SystemLanguageViewModel, CreateSystemLanguageCommand>()
                .ConstructUsing(c => new CreateSystemLanguageCommand(c.Name, c.DisplayName, c.NativeName, c.LanguageShortName, c.RegionShortName, c.IsActive, c.IsSystemic));
            CreateMap<SystemLanguageViewModel, EditSystemLanguageCommand>()
                .ConstructUsing(c => new EditSystemLanguageCommand(c.Id, c.Name, c.DisplayName, c.NativeName, c.LanguageShortName, c.RegionShortName, c.IsActive, c.IsSystemic));
            CreateMap<SystemLanguageViewModel, DeleteSystemLanguageCommand>()
                .ConstructUsing(c => new DeleteSystemLanguageCommand(c.Id, c.Name, c.DisplayName, c.NativeName, c.LanguageShortName, c.RegionShortName, c.IsActive, c.IsSystemic));
            CreateMap<CreateSystemLanguageCommand, SystemLanguage>();
            CreateMap<EditSystemLanguageCommand, SystemLanguage>();
            CreateMap<DeleteSystemLanguageCommand, SystemLanguage>();

            CreateMap<SystemRouteViewModel, CreateSystemRouteCommand>()
                .ConstructUsing(c => new CreateSystemRouteCommand(c.ControllerName, c.ActionName, c.QueryString, c.DisplayName, c.Type, c.FunctionId));
            CreateMap<SystemRouteViewModel, EditSystemRouteCommand>()
                .ConstructUsing(c => new EditSystemRouteCommand(c.Id, c.ControllerName, c.ActionName, c.QueryString, c.DisplayName, c.Type, c.FunctionId));
            CreateMap<SystemRouteViewModel, DeleteSystemRouteCommand>()
                .ConstructUsing(c => new DeleteSystemRouteCommand(c.Id));
            CreateMap<CreateSystemRouteCommand, SystemRoute>();
            CreateMap<EditSystemRouteCommand, SystemRoute>();
            CreateMap<DeleteSystemRouteCommand, SystemRoute>();

            CreateMap<SystemTranslateViewModel, CreateSystemTranslateCommand>()
                .ConstructUsing(c => new CreateSystemTranslateCommand(c.Key, c.Value, c.Type, c.SystemType, c.LanguageId));
            CreateMap<CreateSystemTranslateCommand, SystemTranslate>();
            CreateMap<EditSystemTranslateCommand, SystemTranslate>();
            CreateMap<DeleteSystemTranslateCommand, SystemTranslate>();

            CreateMap<SystemTranslateViewModel, EditSystemTranslateCommand>()
                .ConstructUsing(c => new EditSystemTranslateCommand(c.Key, c.Value, c.Type, c.SystemType, c.LanguageId));

            CreateMap<WorkflowInfoViewModel, CreateWorkflowInfoCommand>()
                .ConstructUsing(c => new CreateWorkflowInfoCommand(c.Sequence, c.CreatorId));
            CreateMap<WorkflowInfoViewModel, EditWorkflowInfoCommand>()
                .ConstructUsing(c => new EditWorkflowInfoCommand(c.Id, c.Sequence, c.CreateDateTime, c.CreatorId, c.ModifierUserId));
            CreateMap<WorkflowInfoViewModel, DeleteWorkflowInfoCommand>()
                .ConstructUsing(c => new DeleteWorkflowInfoCommand(c.Id, c.Sequence, c.CreateDateTime, c.CreatorId, c.ModifierUserId));
            CreateMap<CreateWorkflowInfoCommand, WorkflowInfo>();
            CreateMap<EditWorkflowInfoCommand, WorkflowInfo>();
            CreateMap<DeleteWorkflowInfoCommand, WorkflowInfo>();

            CreateMap<WorkflowMessageViewModel, CreateWorkflowMessageCommand>()
                .ConstructUsing(c => new CreateWorkflowMessageCommand(c.Title, c.MessageContent, c.IsDone, c.Type,c.TreeId, c.RelatedMessageId, c.WorkflowStepId));
            CreateMap<WorkflowMessageViewModel, EditWorkflowMessageCommand>()
                .ConstructUsing(c => new EditWorkflowMessageCommand(c.Id, c.Title, c.MessageContent, c.IsDone, c.Type, c.TreeId, c.RelatedMessageId, c.WorkflowStepId));
            CreateMap<WorkflowMessageViewModel, DeleteWorkflowMessageCommand>()
                .ConstructUsing(c => new DeleteWorkflowMessageCommand(c.Id));
            CreateMap<CreateWorkflowMessageCommand, WorkflowMessage>();
            CreateMap<EditWorkflowMessageCommand, WorkflowMessage>();
            CreateMap<DeleteWorkflowMessageCommand, WorkflowMessage>();
            CreateMap<GetWorkflowMessageSidebarCommand, WorkflowMessageSidebarViewModel>();
            CreateMap<GetWorkflowMessageContentCommand, WorkflowMessageContentViewModel>();


            CreateMap<WorkflowMessageCategoryViewModel, CreateWorkflowMessageCategoryCommand>()
                .ConstructUsing(c => new CreateWorkflowMessageCategoryCommand(c.Title, c.UserId));
            CreateMap<WorkflowMessageCategoryViewModel, EditWorkflowMessageCategoryCommand>()
                .ConstructUsing(c => new EditWorkflowMessageCategoryCommand(c.Id, c.Title, c.UserId));
            CreateMap<WorkflowMessageCategoryViewModel, DeleteWorkflowMessageCategoryCommand>()
                .ConstructUsing(c => new DeleteWorkflowMessageCategoryCommand(c.Id, c.Title, c.UserId));
            CreateMap<CreateWorkflowMessageCategoryCommand, WorkflowMessageCategory>();
            CreateMap<EditWorkflowMessageCategoryCommand, WorkflowMessageCategory>();
            CreateMap<DeleteWorkflowMessageCategoryCommand, WorkflowMessageCategory>();

            //CreateMap<WorkflowRecipientViewModel, CreateWorkflowRecipientCommand>()
            //    .ConstructUsing(c => new CreateWorkflowRecipientCommand(c.IsRead, c.IsDeleted, c.ReminderDateTime, c.ReceiverUserId, c.CategoryId));
            //CreateMap<WorkflowRecipientViewModel, EditWorkflowRecipientCommand>()
            //    .ConstructUsing(c => new EditWorkflowRecipientCommand(c.Id, c.IsRead, c.IsDeleted, c.ReminderDateTime, c.ReceiverUserId, c.CategoryId));
            //CreateMap<WorkflowRecipientViewModel, DeleteWorkflowRecipientCommand>()
            //    .ConstructUsing(c => new DeleteWorkflowRecipientCommand(c.Id, c.IsRead, c.IsDeleted, c.ReminderDateTime, c.ReceiverUserId, c.CategoryId));
            CreateMap<CreateWorkflowRecipientCommand, WorkflowRecipient>();
            CreateMap<EditWorkflowRecipientCommand, WorkflowRecipient>();
            CreateMap<DeleteWorkflowRecipientCommand, WorkflowRecipient>();

            CreateMap<WorkflowStepViewModel, CreateWorkflowStepCommand>()
                .ConstructUsing(c => new CreateWorkflowStepCommand(c.Title,c.EntrySequence, c.ReturnToStepSequence, c.Status, c.WorkflowInfoId, c.FunctionId, c.RouteId, c.PreviousStepId, c.CreatorId, c.ModifierId));
            CreateMap<WorkflowStepViewModel, EditWorkflowStepCommand>()
                .ConstructUsing(c => new EditWorkflowStepCommand(c.Id, c.Title, c.EntrySequence, c.ReturnToStepSequence, c.Status, c.WorkflowInfoId, c.FunctionId, c.RouteId, c.PreviousStepId, c.CreateDateTime, c.CreatorId, c.ModifierId));
            CreateMap<WorkflowStepViewModel, DeleteWorkflowStepCommand>()
                .ConstructUsing(c => new DeleteWorkflowStepCommand(c.Id));
            CreateMap<CreateWorkflowStepCommand, WorkflowStep>();
            CreateMap<EditWorkflowStepCommand, WorkflowStep>();
            CreateMap<DeleteWorkflowStepCommand, WorkflowStep>();
            CreateMap<MakeCategoryFromFunctionsCommand, MakeCategoryFromFunctionsViewModel>();

            CreateMap<WorkflowStepDataViewModel, CreateWorkflowStepDataCommand>()
                .ConstructUsing(c => new CreateWorkflowStepDataCommand(c.PropertyName, c.PropertyValue, c.PropertyType, c.WorkflowStepId));
            CreateMap<WorkflowStepDataViewModel, EditWorkflowStepDataCommand>()
                .ConstructUsing(c => new EditWorkflowStepDataCommand(c.Id, c.PropertyName, c.PropertyValue, c.PropertyType, c.WorkflowStepId));
            CreateMap<WorkflowStepDataViewModel, DeleteWorkflowStepDataCommand>()
                .ConstructUsing(c => new DeleteWorkflowStepDataCommand(c.Id));
            CreateMap<CreateWorkflowStepDataCommand, WorkflowStepData>();
            CreateMap<EditWorkflowStepDataCommand, WorkflowStepData>();
            CreateMap<DeleteWorkflowStepDataCommand, WorkflowStepData>();
        }
    }
}
