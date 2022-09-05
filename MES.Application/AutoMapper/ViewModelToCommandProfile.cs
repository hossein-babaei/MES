using AutoMapper;
using MES.Application.ViewModels.Message;
using MES.Application.ViewModels.Scheduler;
using MES.Application.ViewModels.SupportTicketing;
using MES.Application.ViewModels.System;
using MES.Application.ViewModels.Workflow;
using MES.Application.ViewModels.WorkflowProcess;
using MES.Domain.Commands.Message.Message;
using MES.Domain.Commands.Message.MessageGroup;
using MES.Domain.Commands.Message.MessageRecipient;
using MES.Domain.Commands.Message.MessageRoom;
using MES.Domain.Commands.Message.MessageRoomUser;
using MES.Domain.Commands.Message.MessageUsersStatus;
using MES.Domain.Commands.Scheduler.SchedulerAction;
using MES.Domain.Commands.Scheduler.SchedulerActionPlan;
using MES.Domain.Commands.Scheduler.SchedulerPlan;
using MES.Domain.Commands.SupportTicketing.SupportTicketingMessage;
using MES.Domain.Commands.SupportTicketing.SupportTicketingRoom;
using MES.Domain.Commands.SupportTicketing.SupportTicketingSupporter;
using MES.Domain.Commands.SupportTicketing.SupportTicketingSupporterAccess;
using MES.Domain.Commands.SupportTicketing.SupportTicketingType;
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
using MES.Domain.Commands.System.SystemFunctionModel;
using MES.Domain.Commands.System.SystemLanguage;
using MES.Domain.Commands.System.SystemLoginSlider;
using MES.Domain.Commands.System.SystemMail;
using MES.Domain.Commands.System.SystemModel;
using MES.Domain.Commands.System.SystemModelProperty;
using MES.Domain.Commands.System.SystemModule;
using MES.Domain.Commands.System.SystemNavigationMap;
using MES.Domain.Commands.System.SystemNavigationMapIconGallery;
using MES.Domain.Commands.System.SystemNavigationMapType;
using MES.Domain.Commands.System.SystemReport;
using MES.Domain.Commands.System.SystemReportConnection;
using MES.Domain.Commands.System.SystemReportDataParameter;
using MES.Domain.Commands.System.SystemReportDataParameterSystemicValue;
using MES.Domain.Commands.System.SystemReportListParameter;
using MES.Domain.Commands.System.SystemReportListParameterDetail;
using MES.Domain.Commands.System.SystemReportParameter;
using MES.Domain.Commands.System.SystemReportQueryData;
using MES.Domain.Commands.System.SystemRole;
using MES.Domain.Commands.System.SystemRoute;
using MES.Domain.Commands.System.SystemSearchModel;
using MES.Domain.Commands.System.SystemSearchModelProperty;
using MES.Domain.Commands.System.SystemSecurityRolePermission;
using MES.Domain.Commands.System.SystemSecurityRolePermissionType;
using MES.Domain.Commands.System.SystemSecurityUserPermission;
using MES.Domain.Commands.System.SystemSecurityUserPermissionType;
using MES.Domain.Commands.System.SystemSubModule;
using MES.Domain.Commands.System.SystemTranslate;
using MES.Domain.Commands.System.SystemUser;
using MES.Domain.Commands.Workflow.WorkflowInfo;
using MES.Domain.Commands.Workflow.WorkflowMessage;
using MES.Domain.Commands.Workflow.WorkflowMessageCategory;
using MES.Domain.Commands.Workflow.WorkflowRecipient;
using MES.Domain.Commands.Workflow.WorkflowStep;
using MES.Domain.Commands.Workflow.WorkflowStepData;
using MES.Domain.Commands.WorkflowProcess.WorkflowProcessTemplate;
using MES.Domain.Models.Workflow;

namespace MES.Application.AutoMapper
{
    public class ViewModelToCommandProfile : Profile
    {
        public ViewModelToCommandProfile()
        {

            CreateMap<MessageGroupViewModel, CreateMessageGroupCommand>()
                .ConstructUsing(c => new CreateMessageGroupCommand(c.ValidFrom, c.ValidTo, c.Title, c.Type, c.Avatar, c.OwnerUserId, c.MessageRoomId));
            CreateMap<MessageGroupViewModel, EditMessageGroupCommand>()
                .ConstructUsing(c => new EditMessageGroupCommand(c.Id, c.ValidFrom, c.ValidTo, c.Title, c.Type, c.Avatar, c.OwnerUserId, c.MessageRoomId));
            CreateMap<MessageGroupViewModel, DeleteMessageGroupCommand>()
                .ConstructUsing(c => new DeleteMessageGroupCommand(c.Id));

            CreateMap<MessageRecipientViewModel, CreateMessageRecipientCommand>()
                .ConstructUsing(c => new CreateMessageRecipientCommand(c.IsRead, c.ReadDateTime, c.MessageId, c.UserId));
            CreateMap<MessageRecipientViewModel, EditMessageRecipientCommand>()
                .ConstructUsing(c => new EditMessageRecipientCommand(c.Id, c.IsRead, c.ReadDateTime, c.MessageId, c.UserId));
            CreateMap<MessageRecipientViewModel, DeleteMessageRecipientCommand>()
                .ConstructUsing(c => new DeleteMessageRecipientCommand(c.Id));

            CreateMap<MessageRoomViewModel, CreateMessageRoomCommand>()
                .ConstructUsing(c => new CreateMessageRoomCommand(c.CreatedAt, c.UpdatedAt, c.StartedByUserId, c.GroupId));
            CreateMap<MessageRoomViewModel, EditMessageRoomCommand>()
                .ConstructUsing(c => new EditMessageRoomCommand(c.Id, c.CreatedAt, c.UpdatedAt, c.StartedByUserId, c.GroupId));
            CreateMap<MessageRoomViewModel, DeleteMessageRoomCommand>()
                .ConstructUsing(c => new DeleteMessageRoomCommand(c.Id));

            CreateMap<MessageRoomUserViewModel, CreateMessageRoomUserCommand>()
                .ConstructUsing(c => new CreateMessageRoomUserCommand(c.ValidFrom, c.ValidTo, c.MessageRoomId, c.UserId));
            CreateMap<MessageRoomUserViewModel, EditMessageRoomUserCommand>()
                .ConstructUsing(c => new EditMessageRoomUserCommand(c.Id, c.ValidFrom, c.ValidTo, c.MessageRoomId, c.UserId));
            CreateMap<MessageRoomUserViewModel, DeleteMessageRoomUserCommand>()
                .ConstructUsing(c => new DeleteMessageRoomUserCommand(c.Id));

            CreateMap<MessageViewModel, CreateMessageCommand>()
                .ConstructUsing(c => new CreateMessageCommand(c.CreatedAt, c.MessageContent, c.MessageFile, c.MessageRoomId, c.ReplyMessageId, c.SenderId));
            CreateMap<MessageViewModel, EditMessageCommand>()
                .ConstructUsing(c => new EditMessageCommand(c.Id, c.CreatedAt, c.MessageContent, c.MessageFile, c.MessageRoomId, c.ReplyMessageId, c.SenderId));
            CreateMap<MessageViewModel, DeleteMessageCommand>()
                .ConstructUsing(c => new DeleteMessageCommand(c.Id));

            CreateMap<MessageUsersStatusViewModel, CreateMessageUsersStatusCommand>()
                .ConstructUsing(c => new CreateMessageUsersStatusCommand(c.IsOnline, c.LastSeen, c.ConnectionId, c.UserId));
            CreateMap<MessageUsersStatusViewModel, EditMessageUsersStatusCommand>()
                .ConstructUsing(c => new EditMessageUsersStatusCommand(c.Id, c.IsOnline, c.LastSeen, c.ConnectionId, c.UserId));
            CreateMap<MessageUsersStatusViewModel, DeleteMessageUsersStatusCommand>()
                .ConstructUsing(c => new DeleteMessageUsersStatusCommand(c.Id));

            CreateMap<SchedulerActionViewModel, CreateSchedulerActionCommand>()
                .ConstructUsing(c => new CreateSchedulerActionCommand(c.BaseUrl, c.ActionName, c.QueryString, c.IsActive, c.IsSystemic, c.ActionType, c.UserId));
            CreateMap<SchedulerActionViewModel, EditSchedulerActionCommand>()
                .ConstructUsing(c => new EditSchedulerActionCommand(c.Id, c.BaseUrl, c.ActionName, c.QueryString, c.IsActive, c.IsSystemic, c.ActionType, c.UserId));
            CreateMap<SchedulerActionViewModel, DeleteSchedulerActionCommand>()
                .ConstructUsing(c => new DeleteSchedulerActionCommand(c.Id));

            CreateMap<SchedulerActionPlanViewModel, CreateSchedulerActionPlanCommand>()
                .ConstructUsing(c => new CreateSchedulerActionPlanCommand(c.LastRun, c.SchedulerActionId, c.SchedulerPlanId));
            CreateMap<SchedulerActionPlanViewModel, EditSchedulerActionPlanCommand>()
                .ConstructUsing(c => new EditSchedulerActionPlanCommand(c.Id, c.LastRun, c.SchedulerActionId, c.SchedulerPlanId));
            CreateMap<SchedulerActionPlanViewModel, DeleteSchedulerActionPlanCommand>()
                .ConstructUsing(c => new DeleteSchedulerActionPlanCommand(c.Id));

            CreateMap<SchedulerPlanViewModel, CreateSchedulerPlanCommand>()
                .ConstructUsing(c => new CreateSchedulerPlanCommand(c.Title, c.Type, c.Frequency, c.RecursEvery, c.OneTimeOccurrenceTime, c.Weekdays, c.DayOfMonth, c.DailyFrequenceType, c.DailyOnceTime, c.DailyEveryTime, c.DailyEveryType, c.DailyEveryStartingAtTime, c.DailyEveryEndingAtTime, c.StartDate, c.EndDate, c.IsActive));
            CreateMap<SchedulerPlanViewModel, EditSchedulerPlanCommand>()
                .ConstructUsing(c => new EditSchedulerPlanCommand(c.Id, c.Title, c.Type, c.Frequency, c.RecursEvery, c.OneTimeOccurrenceTime, c.Weekdays, c.DayOfMonth, c.DailyFrequenceType, c.DailyOnceTime, c.DailyEveryTime, c.DailyEveryType, c.DailyEveryStartingAtTime, c.DailyEveryEndingAtTime, c.StartDate, c.EndDate, c.IsActive));
            CreateMap<SchedulerPlanViewModel, DeleteSchedulerPlanCommand>()
                .ConstructUsing(c => new DeleteSchedulerPlanCommand(c.Id));

            CreateMap<SupportTicketingMessageViewModel, CreateSupportTicketingMessageCommand>()
                .ConstructUsing(c => new CreateSupportTicketingMessageCommand(c.CreatedAt, c.Content, c.Attachment, c.AttachmentName, c.SupportTicketingRoomId, c.SenderId));
            CreateMap<SupportTicketingMessageViewModel, EditSupportTicketingMessageCommand>()
                .ConstructUsing(c => new EditSupportTicketingMessageCommand(c.Id, c.CreatedAt, c.Content, c.Attachment, c.AttachmentName, c.SupportTicketingRoomId, c.SenderId));
            CreateMap<SupportTicketingMessageViewModel, DeleteSupportTicketingMessageCommand>()
                .ConstructUsing(c => new DeleteSupportTicketingMessageCommand(c.Id));

            CreateMap<SupportTicketingRoomViewModel, CreateSupportTicketingRoomCommand>()
                .ConstructUsing(c => new CreateSupportTicketingRoomCommand(c.CreatedAt, c.UpdatedAt, c.TicketCode, c.Subject, c.Status, c.StartedByUserId, c.EndedByUserId, c.SupporterId, c.SupportTicketingTypeId, c.SubModuleId, c.FunctionId));
            CreateMap<SupportTicketingRoomViewModel, EditSupportTicketingRoomCommand>()
                .ConstructUsing(c => new EditSupportTicketingRoomCommand(c.Id, c.CreatedAt, c.UpdatedAt, c.TicketCode, c.Subject, c.Status, c.StartedByUserId, c.EndedByUserId, c.SupporterId, c.SupportTicketingTypeId, c.SubModuleId, c.FunctionId));
            CreateMap<SupportTicketingRoomViewModel, DeleteSupportTicketingRoomCommand>()
                .ConstructUsing(c => new DeleteSupportTicketingRoomCommand(c.Id));

            CreateMap<SupportTicketingSupporterAccessViewModel, CreateSupportTicketingSupporterAccessCommand>()
                .ConstructUsing(c => new CreateSupportTicketingSupporterAccessCommand(c.ValidFrom, c.ValidTo, c.SupporterId, c.SubModuleId, c.FunctionId));
            CreateMap<SupportTicketingSupporterAccessViewModel, EditSupportTicketingSupporterAccessCommand>()
                .ConstructUsing(c => new EditSupportTicketingSupporterAccessCommand(c.Id, c.ValidFrom, c.ValidTo, c.SupporterId, c.SubModuleId, c.FunctionId));
            CreateMap<SupportTicketingSupporterAccessViewModel, DeleteSupportTicketingSupporterAccessCommand>()
                .ConstructUsing(c => new DeleteSupportTicketingSupporterAccessCommand(c.Id));

            CreateMap<SupportTicketingSupporterViewModel, CreateSupportTicketingSupporterCommand>()
                .ConstructUsing(c => new CreateSupportTicketingSupporterCommand(c.NickName, c.ValidFrom, c.ValidTo, c.UserId));
            CreateMap<SupportTicketingSupporterViewModel, EditSupportTicketingSupporterCommand>()
                .ConstructUsing(c => new EditSupportTicketingSupporterCommand(c.Id, c.NickName, c.ValidFrom, c.ValidTo, c.UserId));
            CreateMap<SupportTicketingSupporterViewModel, DeleteSupportTicketingSupporterCommand>()
                .ConstructUsing(c => new DeleteSupportTicketingSupporterCommand(c.Id));

            CreateMap<SupportTicketingTypeViewModel, CreateSupportTicketingTypeCommand>()
                .ConstructUsing(c => new CreateSupportTicketingTypeCommand(c.Title, c.DefaultMessage, c.CloseTicketAfterHours, c.ValidFrom, c.ValidTo));
            CreateMap<SupportTicketingTypeViewModel, EditSupportTicketingTypeCommand>()
                .ConstructUsing(c => new EditSupportTicketingTypeCommand(c.Id, c.Title, c.DefaultMessage, c.CloseTicketAfterHours, c.ValidFrom, c.ValidTo));
            CreateMap<SupportTicketingTypeViewModel, DeleteSupportTicketingTypeCommand>()
                .ConstructUsing(c => new DeleteSupportTicketingTypeCommand(c.Id));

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

            CreateMap<SystemNavigationMapIconGalleryViewModel, CreateSystemNavigationMapIconGalleryCommand>()
                .ConstructUsing(c => new CreateSystemNavigationMapIconGalleryCommand(c.IconName));
            CreateMap<SystemNavigationMapIconGalleryViewModel, EditSystemNavigationMapIconGalleryCommand>()
                .ConstructUsing(c => new EditSystemNavigationMapIconGalleryCommand(c.Id, c.IconName));
            CreateMap<SystemNavigationMapIconGalleryViewModel, DeleteSystemNavigationMapIconGalleryCommand>()
                .ConstructUsing(c => new DeleteSystemNavigationMapIconGalleryCommand(c.Id));

            CreateMap<SystemReportConnectionViewModel, CreateSystemReportConnectionCommand>()
                .ConstructUsing(c => new CreateSystemReportConnectionCommand(c.Title, c.ConnectionString, c.DatabaseType));
            CreateMap<SystemReportConnectionViewModel, EditSystemReportConnectionCommand>()
                .ConstructUsing(c => new EditSystemReportConnectionCommand(c.Id, c.Title, c.ConnectionString, c.DatabaseType));
            CreateMap<SystemReportConnectionViewModel, DeleteSystemReportConnectionCommand>()
                .ConstructUsing(c => new DeleteSystemReportConnectionCommand(c.Id));

            CreateMap<SystemReportDataParameterViewModel, CreateSystemReportDataParameterCommand>()
                .ConstructUsing(c => new CreateSystemReportDataParameterCommand(c.SystemReportId, c.SystemReportParameterId, c.FilterColumn, c.FilterColumnType, c.FilterOperator, c.DefaultValue, c.LookupPlaceholder, c.SystemicValueVisibility, c.SystemicValueId, c.Row, c.Column));
            CreateMap<SystemReportDataParameterViewModel, EditSystemReportDataParameterCommand>()
                .ConstructUsing(c => new EditSystemReportDataParameterCommand(c.Id, c.SystemReportId, c.SystemReportParameterId, c.FilterColumn, c.FilterColumnType, c.FilterOperator, c.DefaultValue, c.LookupPlaceholder, c.SystemicValueVisibility, c.SystemicValueId, c.Row, c.Column));
            CreateMap<SystemReportDataParameterViewModel, DeleteSystemReportDataParameterCommand>()
                .ConstructUsing(c => new DeleteSystemReportDataParameterCommand(c.Id));

            CreateMap<SystemReportDataParameterSystemicValueViewModel, CreateSystemReportDataParameterSystemicValueCommand>()
                .ConstructUsing(c => new CreateSystemReportDataParameterSystemicValueCommand(c.ValueTitle, c.ValueType));
            CreateMap<SystemReportDataParameterSystemicValueViewModel, EditSystemReportDataParameterSystemicValueCommand>()
                .ConstructUsing(c => new EditSystemReportDataParameterSystemicValueCommand(c.Id, c.ValueTitle, c.ValueType));
            CreateMap<SystemReportDataParameterSystemicValueViewModel, DeleteSystemReportDataParameterSystemicValueCommand>()
                .ConstructUsing(c => new DeleteSystemReportDataParameterSystemicValueCommand(c.Id));

            CreateMap<SystemReportListParameterViewModel, CreateSystemReportListParameterCommand>()
                .ConstructUsing(c => new CreateSystemReportListParameterCommand(c.Title));
            CreateMap<SystemReportListParameterViewModel, EditSystemReportListParameterCommand>()
                .ConstructUsing(c => new EditSystemReportListParameterCommand(c.Id, c.Title));
            CreateMap<SystemReportListParameterViewModel, DeleteSystemReportListParameterCommand>()
                .ConstructUsing(c => new DeleteSystemReportListParameterCommand(c.Id));

            CreateMap<SystemReportListParameterDetailViewModel, CreateSystemReportListParameterDetailCommand>()
                .ConstructUsing(c => new CreateSystemReportListParameterDetailCommand(c.ListKey, c.ListValue, c.ReportListParameterId));
            CreateMap<SystemReportListParameterDetailViewModel, EditSystemReportListParameterDetailCommand>()
                .ConstructUsing(c => new EditSystemReportListParameterDetailCommand(c.Id, c.ListKey, c.ListValue));
            CreateMap<SystemReportListParameterDetailViewModel, DeleteSystemReportListParameterDetailCommand>()
                .ConstructUsing(c => new DeleteSystemReportListParameterDetailCommand(c.Id));

            CreateMap<SystemReportParameterViewModel, CreateSystemReportParameterCommand>()
                .ConstructUsing(c => new CreateSystemReportParameterCommand(c.Title, c.ParameterType, c.SystemReportListParameterId));
            CreateMap<SystemReportParameterViewModel, EditSystemReportParameterCommand>()
                .ConstructUsing(c => new EditSystemReportParameterCommand(c.Id, c.Title, c.ParameterType, c.SystemReportListParameterId));
            CreateMap<SystemReportParameterViewModel, DeleteSystemReportParameterCommand>()
                .ConstructUsing(c => new DeleteSystemReportParameterCommand(c.Id));

            CreateMap<SystemReportQueryDataViewModel, CreateSystemReportQueryDataCommand>()
                .ConstructUsing(c => new CreateSystemReportQueryDataCommand(c.Title, c.QueryString));
            CreateMap<SystemReportQueryDataViewModel, EditSystemReportQueryDataCommand>()
                .ConstructUsing(c => new EditSystemReportQueryDataCommand(c.Id, c.Title, c.QueryString));
            CreateMap<SystemReportQueryDataViewModel, DeleteSystemReportQueryDataCommand>()
                .ConstructUsing(c => new DeleteSystemReportQueryDataCommand(c.Id));

            CreateMap<SystemReportViewModel, CreateSystemReportCommand>()
                .ConstructUsing(c => new CreateSystemReportCommand(c.Title, c.ReportType, c.ReportDataType, c.MaximumParameterDisplayColumn, c.SystemReportConnectionId, c.SystemReportQueryDataId, c.StoredProcedureName, c.SystemFunctionId));
            CreateMap<SystemReportViewModel, EditSystemReportCommand>()
                .ConstructUsing(c => new EditSystemReportCommand(c.Id, c.Title, c.ReportType, c.ReportDataType, c.MaximumParameterDisplayColumn, c.SystemReportConnectionId, c.SystemReportQueryDataId, c.StoredProcedureName, c.SystemFunctionId));
            CreateMap<SystemReportViewModel, DeleteSystemReportCommand>()
                .ConstructUsing(c => new DeleteSystemReportCommand(c.Id));

            CreateMap<SystemFunctionViewModel, CreateSystemFunctionCommand>()
                .ConstructUsing(c => new CreateSystemFunctionCommand(c.Name, c.TableName, c.TableId, c.Code, c.Predecessor, c.CreateDate, c.LastModifiedDate, c.CreatorId, c.SubModuleId));
            CreateMap<SystemFunctionViewModel, EditSystemFunctionCommand>()
                .ConstructUsing(c => new EditSystemFunctionCommand(c.Id, c.Name, c.TableName, c.TableId, c.Code, c.Predecessor, c.CreateDate, c.LastModifiedDate, c.ValidFrom, c.ValidTo, c.CreatorId, c.SubModuleId));
            CreateMap<SystemFunctionViewModel, DeleteSystemFunctionCommand>()
                .ConstructUsing(c => new DeleteSystemFunctionCommand(c.Id));

            CreateMap<SystemFunctionModelViewModel, CreateSystemFunctionModelCommand>()
                .ConstructUsing(c => new CreateSystemFunctionModelCommand(c.Sequence, c.LevelNumber, c.SystemModelId, c.SystemFunctionId));
            CreateMap<SystemFunctionModelViewModel, EditSystemFunctionModelCommand>()
                .ConstructUsing(c => new EditSystemFunctionModelCommand(c.Id, c.Sequence, c.LevelNumber, c.SystemModelId, c.SystemFunctionId));
            CreateMap<SystemFunctionModelViewModel, DeleteSystemFunctionModelCommand>()
                .ConstructUsing(c => new DeleteSystemFunctionModelCommand(c.Id));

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
                .ConstructUsing(c => new CreateSystemRouteCommand(c.ControllerName, c.ActionName, c.QueryString, c.DisplayName, c.Type, c.FunctionId, c.SystemTranslateId));
            CreateMap<SystemRouteViewModel, EditSystemRouteCommand>()
                .ConstructUsing(c => new EditSystemRouteCommand(c.Id, c.ControllerName, c.ActionName, c.QueryString, c.DisplayName, c.Type, c.FunctionId, c.SystemTranslateId));
            CreateMap<SystemRouteViewModel, DeleteSystemRouteCommand>()
                .ConstructUsing(c => new DeleteSystemRouteCommand(c.Id));

            CreateMap<SystemSearchModelViewModel, CreateSystemSearchModelCommand>()
               .ConstructUsing(c => new CreateSystemSearchModelCommand(c.Name, c.Path, c.Namespace, c.SearchPath, c.AutoCompletePath, c.DefaultSelectedProperty, c.RelatedDomainModelName));
            CreateMap<SystemSearchModelViewModel, EditSystemSearchModelCommand>()
                .ConstructUsing(c => new EditSystemSearchModelCommand(c.Id, c.Name, c.Path, c.Namespace, c.SearchPath, c.AutoCompletePath, c.DefaultSelectedProperty, c.RelatedDomainModelName));
            CreateMap<SystemSearchModelViewModel, DeleteSystemSearchModelCommand>()
                .ConstructUsing(c => new DeleteSystemSearchModelCommand(c.Id));

            CreateMap<SystemSearchModelPropertyViewModel, CreateSystemSearchModelPropertyCommand>()
                .ConstructUsing(c => new CreateSystemSearchModelPropertyCommand(c.Type, c.Name, c.RelationType, c.AutoCompleteStatus, c.SystemSearchModelId));
            CreateMap<SystemSearchModelPropertyViewModel, EditSystemSearchModelPropertyCommand>()
                .ConstructUsing(c => new EditSystemSearchModelPropertyCommand(c.Id, c.Type, c.Name, c.RelationType, c.AutoCompleteStatus, c.SystemSearchModelId));
            CreateMap<SystemSearchModelPropertyViewModel, DeleteSystemSearchModelPropertyCommand>()
                .ConstructUsing(c => new DeleteSystemSearchModelPropertyCommand(c.Id));

            CreateMap<SystemSecurityRolePermissionViewModel, CreateSystemSecurityRolePermissionCommand>()
                .ConstructUsing(c => new CreateSystemSecurityRolePermissionCommand(c.RoleId, c.ModuleId, c.SubModuleId, c.FunctionId, c.ModelId, c.ModelPropertyId, c.TreeId));
            CreateMap<SystemSecurityRolePermissionViewModel, EditSystemSecurityRolePermissionCommand>()
                .ConstructUsing(c => new EditSystemSecurityRolePermissionCommand(c.Id, c.RoleId, c.ModuleId, c.SubModuleId, c.FunctionId, c.ModelId, c.ModelPropertyId, c.TreeId));
            CreateMap<SystemSecurityRolePermissionViewModel, DeleteSystemSecurityRolePermissionCommand>()
                .ConstructUsing(c => new DeleteSystemSecurityRolePermissionCommand(c.Id));

            CreateMap<SystemSecurityRolePermissionTypeViewModel, CreateSystemSecurityRolePermissionTypeCommand>()
                .ConstructUsing(c => new CreateSystemSecurityRolePermissionTypeCommand(c.Type, c.RolePermissionId));
            CreateMap<SystemSecurityRolePermissionTypeViewModel, EditSystemSecurityRolePermissionTypeCommand>()
                .ConstructUsing(c => new EditSystemSecurityRolePermissionTypeCommand(c.Id, c.Type, c.RolePermissionId));
            CreateMap<SystemSecurityRolePermissionTypeViewModel, DeleteSystemSecurityRolePermissionTypeCommand>()
                .ConstructUsing(c => new DeleteSystemSecurityRolePermissionTypeCommand(c.Id));

            CreateMap<SystemSecurityUserPermissionViewModel, CreateSystemSecurityUserPermissionCommand>()
                .ConstructUsing(c => new CreateSystemSecurityUserPermissionCommand(c.UserId, c.ModuleId, c.SubModuleId, c.FunctionId, c.ModelId, c.ModelPropertyId, c.RolePermissionType));
            CreateMap<SystemSecurityUserPermissionViewModel, EditSystemSecurityUserPermissionCommand>()
                .ConstructUsing(c => new EditSystemSecurityUserPermissionCommand(c.Id, c.UserId, c.ModuleId, c.SubModuleId, c.FunctionId, c.ModelId, c.ModelPropertyId, c.RolePermissionType));
            CreateMap<SystemSecurityUserPermissionViewModel, DeleteSystemSecurityUserPermissionCommand>()
                .ConstructUsing(c => new DeleteSystemSecurityUserPermissionCommand(c.Id));

            CreateMap<SystemSecurityUserPermissionTypeViewModel, CreateSystemSecurityUserPermissionTypeCommand>()
                .ConstructUsing(c => new CreateSystemSecurityUserPermissionTypeCommand(c.Type, c.UserPermissionId));
            CreateMap<SystemSecurityUserPermissionTypeViewModel, EditSystemSecurityUserPermissionTypeCommand>()
                .ConstructUsing(c => new EditSystemSecurityUserPermissionTypeCommand(c.Id, c.Type, c.UserPermissionId));
            CreateMap<SystemSecurityUserPermissionTypeViewModel, DeleteSystemSecurityUserPermissionTypeCommand>()
                .ConstructUsing(c => new DeleteSystemSecurityUserPermissionTypeCommand(c.Id));

            CreateMap<SystemTranslateViewModel, CreateSystemTranslateCommand>()
                .ConstructUsing(c => new CreateSystemTranslateCommand(c.Key, c.Value, c.Type, c.SystemType, c.LanguageId.Value));

            CreateMap<SystemTranslateViewModel, EditSystemTranslateCommand>()
                .ConstructUsing(c => new EditSystemTranslateCommand(c.Key, c.Value, c.Type, c.SystemType, c.LanguageId.Value));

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

            CreateMap<WorkflowStepDataViewModel, CreateWorkflowStepDataCommand>()
                .ConstructUsing(c => new CreateWorkflowStepDataCommand(c.PropertyName, c.PropertyValue, c.PropertyType, c.WorkflowStepId));
            CreateMap<WorkflowStepDataViewModel, EditWorkflowStepDataCommand>()
                .ConstructUsing(c => new EditWorkflowStepDataCommand(c.Id, c.PropertyName, c.PropertyValue, c.PropertyType, c.WorkflowStepId));
            CreateMap<WorkflowStepDataViewModel, DeleteWorkflowStepDataCommand>()
                .ConstructUsing(c => new DeleteWorkflowStepDataCommand(c.Id));

            CreateMap<WorkflowProcessTemplateViewModel, CreateWorkflowProcessTemplateCommand>()
                .ConstructUsing(c => new CreateWorkflowProcessTemplateCommand(c.Title, c.CreateDateTime, c.LastModifiedDateTime, c.CreatorId, c.ModifierUserId));
            CreateMap<WorkflowProcessTemplateViewModel, EditWorkflowProcessTemplateCommand>()
                .ConstructUsing(c => new EditWorkflowProcessTemplateCommand(c.Id, c.Title, c.CreateDateTime, c.LastModifiedDateTime, c.CreatorId, c.ModifierUserId));
            CreateMap<WorkflowProcessTemplateViewModel, DeleteWorkflowProcessTemplateCommand>()
                .ConstructUsing(c => new DeleteWorkflowProcessTemplateCommand(c.Id));
        }
    }
}
