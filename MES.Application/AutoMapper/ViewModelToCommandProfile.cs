using AutoMapper;
using MES.Application.ViewModels.Message;
using MES.Application.ViewModels.System;
using MES.Application.ViewModels.Workflow;
using MES.Domain.Commands.Message.MessageRecipient;
using MES.Domain.Commands.System.SystemAttachment;
using MES.Domain.Commands.System.SystemColumn;
using MES.Domain.Commands.System.SystemCompany;
using MES.Domain.Commands.System.SystemCompanyMailSetting;
using MES.Domain.Commands.System.SystemCompanySmsSetting;
using MES.Domain.Commands.System.SystemCompanySmsTemplate;
using MES.Domain.Commands.System.SystemDatabaseView;
using MES.Domain.Commands.System.SystemEnum;
using MES.Domain.Commands.System.SystemEnumValue;
using MES.Domain.Commands.System.SystemFunction;
using MES.Domain.Commands.System.SystemLanguage;
using MES.Domain.Commands.System.SystemLoginSlider;
using MES.Domain.Commands.System.SystemMail;
using MES.Domain.Commands.System.SystemModel;
using MES.Domain.Commands.System.SystemModelProperty;
using MES.Domain.Commands.System.SystemModule;
using MES.Domain.Commands.System.SystemNavigationMap;
using MES.Domain.Commands.System.SystemNavigationMapType;
using MES.Domain.Commands.System.SystemRole;
using MES.Domain.Commands.System.SystemRoute;
using MES.Domain.Commands.System.SystemSearchModel;
using MES.Domain.Commands.System.SystemSearchModelProperty;
using MES.Domain.Commands.System.SystemSecurityUserPermission;
using MES.Domain.Commands.System.SystemSubModule;
using MES.Domain.Commands.System.SystemTranslate;
using MES.Domain.Commands.System.SystemUser;
using MES.Domain.Commands.Workflow.WorkflowInfo;
using MES.Domain.Commands.Workflow.WorkflowMessage;
using MES.Domain.Commands.Workflow.WorkflowMessageCategory;
using MES.Domain.Commands.Workflow.WorkflowRecipient;
using MES.Domain.Commands.Workflow.WorkflowStep;
using MES.Domain.Commands.Workflow.WorkflowStepData;
using MES.Domain.DirectCommands.Workflow.WorkflowMessage;
using MES.Domain.DirectCommands.Workflow.WorkflowStep;
using MES.Domain.Models.Workflow;

namespace MES.Application.AutoMapper
{
    public class ViewModelToCommandProfile : Profile
    {
        public ViewModelToCommandProfile()
        {
            CreateMap<MessageRecipientViewModel, CreateMessageRecipientCommand>()
                .ConstructUsing(c => new CreateMessageRecipientCommand(c.IsRead, c.ReadDateTime, c.MessageId, c.UserId));
            CreateMap<MessageRecipientViewModel, EditMessageRecipientCommand>()
                .ConstructUsing(c => new EditMessageRecipientCommand(c.Id, c.IsRead, c.ReadDateTime, c.MessageId, c.UserId));
            CreateMap<MessageRecipientViewModel, DeleteMessageRecipientCommand>()
                .ConstructUsing(c => new DeleteMessageRecipientCommand(c.Id));

            CreateMap<SystemAttachmentViewModel, CreateSystemAttachmentCommand>()
                .ConstructUsing(c => new CreateSystemAttachmentCommand(c.Type, c.Name, c.FileName, c.FileExtension, c.FileLocation, c.FileSize, c.VersionNumber, c.RowId));
            CreateMap<SystemAttachmentViewModel, EditSystemAttachmentCommand>()
                .ConstructUsing(c => new EditSystemAttachmentCommand(c.Id, c.Type, c.Name, c.FileName, c.FileExtension, c.FileLocation, c.FileSize, c.VersionNumber, c.IsCheckout, c.UploadedByUserId));
            CreateMap<SystemAttachmentViewModel, DeleteSystemAttachmentCommand>()
                .ConstructUsing(c => new DeleteSystemAttachmentCommand(c.Id));


            CreateMap<SystemCompanyViewModel, CreateSystemCompanyCommand>()
                .ConstructUsing(c => new CreateSystemCompanyCommand(c.Name, c.LanguageId));
            CreateMap<SystemCompanyViewModel, EditSystemCompanyCommand>()
                .ConstructUsing(c => new EditSystemCompanyCommand(c.Id, c.Name, c.LanguageId));
            CreateMap<SystemCompanyViewModel, DeleteSystemCompanyCommand>()
                .ConstructUsing(c => new DeleteSystemCompanyCommand(c.Id));

            CreateMap<SystemRoleViewModel, CreateSystemRoleCommand>()
                .ConstructUsing(c => new CreateSystemRoleCommand(c.Name));
            CreateMap<SystemRoleViewModel, EditSystemRoleCommand>()
                .ConstructUsing(c => new EditSystemRoleCommand(c.Id, c.Name));
            CreateMap<SystemRoleViewModel, DeleteSystemRoleCommand>()
                .ConstructUsing(c => new DeleteSystemRoleCommand(c.Id));

            CreateMap<SystemUserViewModel, CreateSystemUserCommand>()
                .ConstructUsing(c => new CreateSystemUserCommand(c.Password, c.UserName, c.Email, c.EmailConfirmed, c.PhoneNumber, c.PhoneNumberConfirmed, c.Firstname, c.Lastname, c.Avatar, c.AccessibleFromIpAddesses, c.AccessibleFromPcNames, c.ValidFrom, c.ValidTo));
            CreateMap<SystemUserViewModel, EditSystemUserCommand>()
                .ConstructUsing(c => new EditSystemUserCommand(c.Id, c.UserName, c.Email, c.EmailConfirmed, c.PhoneNumber, c.PhoneNumberConfirmed, c.Firstname, c.Lastname, c.Avatar, c.AccessibleFromIpAddesses, c.AccessibleFromPcNames, c.ValidFrom, c.ValidTo));
            CreateMap<SystemUserViewModel, DeleteSystemUserCommand>()
                .ConstructUsing(c => new DeleteSystemUserCommand(c.Id));


            CreateMap<SystemCompanyMailSettingViewModel, CreateSystemCompanyMailSettingCommand>()
                .ConstructUsing(c => new CreateSystemCompanyMailSettingCommand(c.MailType, c.SmtpDomain, c.SmtpPort, c.MailAddress, c.Username, c.Password, c.DisplayName, c.Ssl, c.SystemCompanyId));
            CreateMap<SystemCompanyMailSettingViewModel, EditSystemCompanyMailSettingCommand>()
                .ConstructUsing(c => new EditSystemCompanyMailSettingCommand(c.Id, c.MailType, c.SmtpDomain, c.SmtpPort, c.MailAddress, c.Username, c.Password, c.DisplayName, c.Ssl, c.SystemCompanyId));
            CreateMap<SystemCompanyMailSettingViewModel, DeleteSystemCompanyMailSettingCommand>()
                .ConstructUsing(c => new DeleteSystemCompanyMailSettingCommand(c.Id));


            CreateMap<SystemCompanySmsSettingViewModel, CreateSystemCompanySmsSettingCommand>()
                .ConstructUsing(c => new CreateSystemCompanySmsSettingCommand(c.ProviderName, c.Username, c.Password, c.IsDefault, c.IsActive, c.SystemCompanyId));
            CreateMap<SystemCompanySmsSettingViewModel, EditSystemCompanySmsSettingCommand>()
                .ConstructUsing(c => new EditSystemCompanySmsSettingCommand(c.Id, c.ProviderName, c.Username, c.Password, c.IsDefault, c.IsActive, c.SystemCompanyId));
            CreateMap<SystemCompanySmsSettingViewModel, DeleteSystemCompanySmsSettingCommand>()
                .ConstructUsing(c => new DeleteSystemCompanySmsSettingCommand(c.Id));


            CreateMap<SystemCompanySmsTemplateViewModel, CreateSystemCompanySmsTemplateCommand>()
                .ConstructUsing(c => new CreateSystemCompanySmsTemplateCommand(c.SmsTemplate, c.IsActive, c.TemplateType, c.SystemCompanySmsSettingId));
            CreateMap<SystemCompanySmsTemplateViewModel, EditSystemCompanySmsTemplateCommand>()
                .ConstructUsing(c => new EditSystemCompanySmsTemplateCommand(c.Id, c.SmsTemplate, c.IsActive, c.TemplateType, c.SystemCompanySmsSettingId));
            CreateMap<SystemCompanySmsTemplateViewModel, DeleteSystemCompanySmsTemplateCommand>()
                .ConstructUsing(c => new DeleteSystemCompanySmsTemplateCommand(c.Id));

            CreateMap<SystemColumnViewModel, CreateSystemColumnCommand>()
                .ConstructUsing(c => new CreateSystemColumnCommand(c.Name, c.Type, c.IsDbRequired, c.Length, c.SystemFunctionId));
            CreateMap<SystemColumnViewModel, EditSystemColumnCommand>()
                .ConstructUsing(c => new EditSystemColumnCommand(c.Id, c.Name, c.Type, c.IsDbRequired, c.Length, c.SystemFunctionId));
            CreateMap<SystemColumnViewModel, DeleteSystemColumnCommand>()
                .ConstructUsing(c => new DeleteSystemColumnCommand(c.Id, c.Name, c.Type, c.IsDbRequired, c.Length, c.SystemFunctionId));

            CreateMap<SystemDatabaseViewViewModel, CreateSystemDatabaseViewCommand>()
                .ConstructUsing(c => new CreateSystemDatabaseViewCommand(c.ViewName, c.ViewCommand, c.ViewType));
            CreateMap<SystemDatabaseViewViewModel, EditSystemDatabaseViewCommand>()
                .ConstructUsing(c => new EditSystemDatabaseViewCommand(c.Id, c.ViewName, c.ViewCommand, c.ViewType));
            CreateMap<SystemDatabaseViewViewModel, DeleteSystemDatabaseViewCommand>()
                .ConstructUsing(c => new DeleteSystemDatabaseViewCommand(c.Id));

            CreateMap<SystemEnumViewModel, CreateSystemEnumCommand>()
                .ConstructUsing(c => new CreateSystemEnumCommand(c.Name));
            CreateMap<SystemEnumViewModel, EditSystemEnumCommand>()
                .ConstructUsing(c => new EditSystemEnumCommand(c.Id, c.Name));
            CreateMap<SystemEnumViewModel, DeleteSystemEnumCommand>()
                .ConstructUsing(c => new DeleteSystemEnumCommand(c.Id, c.Name));

            CreateMap<SystemEnumValueViewModel, CreateSystemEnumValueCommand>()
                .ConstructUsing(c => new CreateSystemEnumValueCommand(c.EnumValName, c.EnumValValue, c.EnumId));
            CreateMap<SystemEnumValueViewModel, EditSystemEnumValueCommand>()
                .ConstructUsing(c => new EditSystemEnumValueCommand(c.Id, c.EnumValName, c.EnumValValue, c.EnumId));
            CreateMap<SystemEnumValueViewModel, DeleteSystemEnumValueCommand>()
                .ConstructUsing(c => new DeleteSystemEnumValueCommand(c.Id, c.EnumValName, c.EnumValValue, c.EnumId));

            CreateMap<SystemMailViewModel, CreateSystemMailCommand>()
                .ConstructUsing(c => new CreateSystemMailCommand(c.Attachment, c.Route, c.Subject, c.MailContent, c.SenderUserId));
            CreateMap<SystemMailViewModel, EditSystemMailCommand>()
                .ConstructUsing(c => new EditSystemMailCommand(c.Id, c.Attachment, c.Route, c.Subject, c.MailContent, c.SenderUserId));
            CreateMap<SystemMailViewModel, DeleteSystemMailCommand>()
                .ConstructUsing(c => new DeleteSystemMailCommand(c.Id));

            CreateMap<SystemModelViewModel, CreateSystemModelCommand>()
                .ConstructUsing(c => new CreateSystemModelCommand(c.Name, c.Path, c.Namespace, c.IsSystemic, c.DefaultSelectedProperty));
            CreateMap<SystemModelViewModel, EditSystemModelCommand>()
                .ConstructUsing(c => new EditSystemModelCommand(c.Id, c.Name, c.Path, c.Namespace, c.IsSystemic, c.DefaultSelectedProperty));
            CreateMap<SystemModelViewModel, DeleteSystemModelCommand>()
                .ConstructUsing(c => new DeleteSystemModelCommand(c.Id));

            CreateMap<SystemModelPropertyViewModel, CreateSystemModelPropertyCommand>()
                .ConstructUsing(c => new CreateSystemModelPropertyCommand(c.Type, c.Name, c.RelationType, c.SystemModelId));
            CreateMap<SystemModelPropertyViewModel, EditSystemModelPropertyCommand>()
                .ConstructUsing(c => new EditSystemModelPropertyCommand(c.Id, c.Type, c.Name, c.RelationType, c.SystemModelId));
            CreateMap<SystemModelPropertyViewModel, DeleteSystemModelPropertyCommand>()
                .ConstructUsing(c => new DeleteSystemModelPropertyCommand(c.Id));

            CreateMap<SystemSubModuleViewModel, CreateSystemSubModuleCommand>()
                .ConstructUsing(c => new CreateSystemSubModuleCommand(c.Name, c.ShortName, c.Code, c.Note, c.ModuleId));
            CreateMap<SystemSubModuleViewModel, EditSystemSubModuleCommand>()
                .ConstructUsing(c => new EditSystemSubModuleCommand(c.Id, c.Name, c.ShortName, c.Code, c.Note, c.ValidFrom, c.ValidTo, c.ModuleId));
            CreateMap<SystemSubModuleViewModel, DeleteSystemSubModuleCommand>()
                .ConstructUsing(c => new DeleteSystemSubModuleCommand(c.Id));

            CreateMap<SystemModuleViewModel, CreateSystemModuleCommand>()
                .ConstructUsing(c => new CreateSystemModuleCommand(c.Name, c.ShortName, c.Code));
            CreateMap<SystemModuleViewModel, EditSystemModuleCommand>()
                .ConstructUsing(c => new EditSystemModuleCommand(c.Id, c.Name, c.ShortName, c.Code, c.ValidFrom, c.ValidTo));
            CreateMap<SystemModuleViewModel, DeleteSystemModuleCommand>()
                .ConstructUsing(c => new DeleteSystemModuleCommand(c.Id));

            CreateMap<SystemNavigationMapViewModel, CreateSystemNavigationMapCommand>()
                .ConstructUsing(c => new CreateSystemNavigationMapCommand(c.Title, c.Type, c.Url, c.Sequence, c.Icon, c.ParentId, c.IsChild, c.TreeId, c.TypeId, c.FunctionId, c.RouteId));
            CreateMap<SystemNavigationMapViewModel, EditSystemNavigationMapCommand>()
                .ConstructUsing(c => new EditSystemNavigationMapCommand(c.Id, c.Title, c.Type, c.Url, c.Sequence, c.Icon, c.ParentId, c.IsChild, c.TreeId, c.TypeId, c.FunctionId, c.RouteId));
            CreateMap<SystemNavigationMapViewModel, DeleteSystemNavigationMapCommand>()
                .ConstructUsing(c => new DeleteSystemNavigationMapCommand(c.Id));

            CreateMap<SystemNavigationMapTypeViewModel, CreateSystemNavigationMapTypeCommand>()
                .ConstructUsing(c => new CreateSystemNavigationMapTypeCommand(c.Title, c.IsSystemic));
            CreateMap<SystemNavigationMapTypeViewModel, EditSystemNavigationMapTypeCommand>()
                .ConstructUsing(c => new EditSystemNavigationMapTypeCommand(c.Id, c.Title, c.IsSystemic));
            CreateMap<SystemNavigationMapTypeViewModel, DeleteSystemNavigationMapTypeCommand>()
                .ConstructUsing(c => new DeleteSystemNavigationMapTypeCommand(c.Id));

            CreateMap<SystemFunctionViewModel, CreateSystemFunctionCommand>()
                .ConstructUsing(c => new CreateSystemFunctionCommand(c.Name, c.TableName, c.TableId, c.Code, c.Predecessor, c.CreateDate, c.LastModifiedDate, c.CreatorId, c.SubModuleId, c.SystemModelId));
            CreateMap<SystemFunctionViewModel, EditSystemFunctionCommand>()
                .ConstructUsing(c => new EditSystemFunctionCommand(c.Id, c.Name, c.TableName, c.TableId, c.Code, c.Predecessor, c.CreateDate, c.LastModifiedDate, c.ValidFrom, c.ValidTo, c.CreatorId, c.SubModuleId, c.SystemModelId));
            CreateMap<SystemFunctionViewModel, DeleteSystemFunctionCommand>()
                .ConstructUsing(c => new DeleteSystemFunctionCommand(c.Id));

            CreateMap<SystemLanguageViewModel, CreateSystemLanguageCommand>()
                .ConstructUsing(c => new CreateSystemLanguageCommand(c.Name, c.DisplayName, c.NativeName, c.LanguageShortName, c.RegionShortName, c.IsActive, c.IsSystemic));
            CreateMap<SystemLanguageViewModel, EditSystemLanguageCommand>()
                .ConstructUsing(c => new EditSystemLanguageCommand(c.Id, c.Name, c.DisplayName, c.NativeName, c.LanguageShortName, c.RegionShortName, c.IsActive, c.IsSystemic));
            CreateMap<SystemLanguageViewModel, DeleteSystemLanguageCommand>()
                .ConstructUsing(c => new DeleteSystemLanguageCommand(c.Id, c.Name, c.DisplayName, c.NativeName, c.LanguageShortName, c.RegionShortName, c.IsActive, c.IsSystemic));

            CreateMap<SystemLoginSliderViewModel, CreateSystemLoginSliderCommand>()
                .ConstructUsing(c => new CreateSystemLoginSliderCommand(c.Title, c.Description, c.Url, c.Image, c.Sequence, c.LanguageId));
            CreateMap<SystemLoginSliderViewModel, EditSystemLoginSliderCommand>()
                .ConstructUsing(c => new EditSystemLoginSliderCommand(c.Id, c.Title, c.Description, c.Url, c.Image, c.Sequence, c.LanguageId));
            CreateMap<SystemLoginSliderViewModel, DeleteSystemLoginSliderCommand>()
                .ConstructUsing(c => new DeleteSystemLoginSliderCommand(c.Id));

            CreateMap<SystemRouteViewModel, CreateSystemRouteCommand>()
                .ConstructUsing(c => new CreateSystemRouteCommand(c.ControllerName, c.ActionName, c.QueryString, c.DisplayName, c.Type, c.FunctionId));
            CreateMap<SystemRouteViewModel, EditSystemRouteCommand>()
                .ConstructUsing(c => new EditSystemRouteCommand(c.Id, c.ControllerName, c.ActionName, c.QueryString, c.DisplayName, c.Type, c.FunctionId));
            CreateMap<SystemRouteViewModel, DeleteSystemRouteCommand>()
                .ConstructUsing(c => new DeleteSystemRouteCommand(c.Id));

            CreateMap<SystemSearchModelViewModel, CreateSystemSearchModelCommand>()
               .ConstructUsing(c => new CreateSystemSearchModelCommand(c.Name, c.Path, c.Namespace, c.SearchPath, c.AutoCompletePath, c.DefaultSelectedProperty));
            CreateMap<SystemSearchModelViewModel, EditSystemSearchModelCommand>()
                .ConstructUsing(c => new EditSystemSearchModelCommand(c.Id, c.Name, c.Path, c.Namespace, c.SearchPath, c.AutoCompletePath, c.DefaultSelectedProperty));
            CreateMap<SystemSearchModelViewModel, DeleteSystemSearchModelCommand>()
                .ConstructUsing(c => new DeleteSystemSearchModelCommand(c.Id));

            CreateMap<SystemSearchModelPropertyViewModel, CreateSystemSearchModelPropertyCommand>()
                .ConstructUsing(c => new CreateSystemSearchModelPropertyCommand(c.Type, c.Name, c.RelationType, c.AutoCompleteStatus, c.SystemSearchModelId));
            CreateMap<SystemSearchModelPropertyViewModel, EditSystemSearchModelPropertyCommand>()
                .ConstructUsing(c => new EditSystemSearchModelPropertyCommand(c.Id, c.Type, c.Name, c.RelationType, c.AutoCompleteStatus, c.SystemSearchModelId));
            CreateMap<SystemSearchModelPropertyViewModel, DeleteSystemSearchModelPropertyCommand>()
                .ConstructUsing(c => new DeleteSystemSearchModelPropertyCommand(c.Id));

            CreateMap<SystemSecurityUserPermissionViewModel, CreateSystemSecurityUserPermissionCommand>()
                .ConstructUsing(c => new CreateSystemSecurityUserPermissionCommand(c.UserId, c.ModuleId, c.SubModuleId, c.FunctionId, c.RolePermissionType));
            CreateMap<SystemSecurityUserPermissionViewModel, EditSystemSecurityUserPermissionCommand>()
                .ConstructUsing(c => new EditSystemSecurityUserPermissionCommand(c.Id, c.UserId, c.ModuleId, c.SubModuleId, c.FunctionId, c.RolePermissionType));
            CreateMap<SystemSecurityUserPermissionViewModel, DeleteSystemSecurityUserPermissionCommand>()
                .ConstructUsing(c => new DeleteSystemSecurityUserPermissionCommand(c.Id));

            CreateMap<SystemTranslateViewModel, CreateSystemTranslateCommand>()
                .ConstructUsing(c => new CreateSystemTranslateCommand(c.Key, c.Value, c.Type, c.SystemType, c.LanguageId));

            CreateMap<SystemTranslateViewModel, EditSystemTranslateCommand>()
                .ConstructUsing(c => new EditSystemTranslateCommand(c.Key, c.Value, c.Type, c.SystemType, c.LanguageId));

            CreateMap<WorkflowInfoViewModel, CreateWorkflowInfoCommand>()
                .ConstructUsing(c => new CreateWorkflowInfoCommand(c.Sequence, c.CreatorId));
            CreateMap<WorkflowInfoViewModel, EditWorkflowInfoCommand>()
                .ConstructUsing(c => new EditWorkflowInfoCommand(c.Id, c.Sequence, c.CreateDateTime, c.CreatorId, c.ModifierUserId));
            CreateMap<WorkflowInfoViewModel, DeleteWorkflowInfoCommand>()
                .ConstructUsing(c => new DeleteWorkflowInfoCommand(c.Id, c.Sequence, c.CreateDateTime, c.CreatorId, c.ModifierUserId));

            CreateMap<WorkflowMessageViewModel, CreateWorkflowMessageCommand>()
                .ConstructUsing(c => new CreateWorkflowMessageCommand(c.Title, c.MessageContent, c.IsDone, c.Type, c.TreeId, c.RelatedMessageId, c.WorkflowStepId));
            CreateMap<WorkflowMessageViewModel, EditWorkflowMessageCommand>()
                .ConstructUsing(c => new EditWorkflowMessageCommand(c.Id, c.Title, c.MessageContent, c.IsDone, c.Type, c.TreeId, c.RelatedMessageId, c.WorkflowStepId));
            CreateMap<WorkflowMessageViewModel, DeleteWorkflowMessageCommand>()
                .ConstructUsing(c => new DeleteWorkflowMessageCommand(c.Id));
            CreateMap<GetWorkflowMessageSidebarCommand, WorkflowMessageSidebarViewModel>();
            CreateMap<GetWorkflowMessageContentCommand, WorkflowMessageContentViewModel>();


            CreateMap<WorkflowMessageCategoryViewModel, CreateWorkflowMessageCategoryCommand>()
                .ConstructUsing(c => new CreateWorkflowMessageCategoryCommand(c.Title, c.UserId));
            CreateMap<WorkflowMessageCategoryViewModel, EditWorkflowMessageCategoryCommand>()
                .ConstructUsing(c => new EditWorkflowMessageCategoryCommand(c.Id, c.Title, c.UserId));
            CreateMap<WorkflowMessageCategoryViewModel, DeleteWorkflowMessageCategoryCommand>()
                .ConstructUsing(c => new DeleteWorkflowMessageCategoryCommand(c.Id, c.Title, c.UserId));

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
                .ConstructUsing(c => new CreateWorkflowStepCommand(c.Title, c.EntrySequence, c.ReturnToStepSequence, c.Status, c.WorkflowInfoId, c.FunctionId, c.RouteId, c.PreviousStepId, c.CreatorId, c.ModifierId));
            CreateMap<WorkflowStepViewModel, EditWorkflowStepCommand>()
                .ConstructUsing(c => new EditWorkflowStepCommand(c.Id, c.Title, c.EntrySequence, c.ReturnToStepSequence, c.Status, c.WorkflowInfoId, c.FunctionId, c.RouteId, c.PreviousStepId, c.CreateDateTime, c.CreatorId, c.ModifierId));
            CreateMap<WorkflowStepViewModel, DeleteWorkflowStepCommand>()
                .ConstructUsing(c => new DeleteWorkflowStepCommand(c.Id));
            CreateMap<MakeCategoryFromFunctionsCommand, MakeCategoryFromFunctionsViewModel>();

            CreateMap<WorkflowStepDataViewModel, CreateWorkflowStepDataCommand>()
                .ConstructUsing(c => new CreateWorkflowStepDataCommand(c.PropertyName, c.PropertyValue, c.PropertyType, c.WorkflowStepId));
            CreateMap<WorkflowStepDataViewModel, EditWorkflowStepDataCommand>()
                .ConstructUsing(c => new EditWorkflowStepDataCommand(c.Id, c.PropertyName, c.PropertyValue, c.PropertyType, c.WorkflowStepId));
            CreateMap<WorkflowStepDataViewModel, DeleteWorkflowStepDataCommand>()
                .ConstructUsing(c => new DeleteWorkflowStepDataCommand(c.Id));
        }
    }
}
