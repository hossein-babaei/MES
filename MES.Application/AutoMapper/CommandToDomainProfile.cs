using AutoMapper;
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
using MES.Domain.Commands.System.SystemHelp;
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
using MES.Domain.Commands.System.SystemReportConnection.Custom;
using MES.Domain.Commands.System.SystemReportDataParameter;
using MES.Domain.Commands.System.SystemReportDataParameterSystemicValue;
using MES.Domain.Commands.System.SystemReportListParameter;
using MES.Domain.Commands.System.SystemReportListParameterDetail;
using MES.Domain.Commands.System.SystemReportListParameterDetail.Custom;
using MES.Domain.Commands.System.SystemReportParameter;
using MES.Domain.Commands.System.SystemReportParameter.Custom;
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
using MES.Domain.Commands.Workflow.WorkflowStep;
using MES.Domain.Commands.Workflow.WorkflowStepData;
using MES.Domain.Commands.WorkflowProcess.WorkflowProcessTemplate;
using MES.Domain.Models;
using MES.Domain.Models.Message;
using MES.Domain.Models.Scheduler;
using MES.Domain.Models.System;
using MES.Domain.Models.Workflow;
using MES.Domain.Models.WorkflowProcess;

namespace MES.Application.AutoMapper
{
    public class CommandToDomainProfile : Profile
    {
        public CommandToDomainProfile()
        {
            CreateMap<CreateMessageCommand, Message>();
            CreateMap<EditMessageCommand, Message>();
            CreateMap<DeleteMessageCommand, Message>();

            CreateMap<CreateMessageGroupCommand, MessageGroup>();
            CreateMap<EditMessageGroupCommand, MessageGroup>();
            CreateMap<DeleteMessageGroupCommand, MessageGroup>();

            CreateMap<CreateMessageRecipientCommand, MessageRecipient>();
            CreateMap<EditMessageRecipientCommand, MessageRecipient>();
            CreateMap<DeleteMessageRecipientCommand, MessageRecipient>();

            CreateMap<CreateMessageRoomCommand, MessageRoom>();
            CreateMap<EditMessageRoomCommand, MessageRoom>();
            CreateMap<DeleteMessageRoomCommand, MessageRoom>();

            CreateMap<CreateMessageRoomUserCommand, MessageRoomUser>();
            CreateMap<EditMessageRoomUserCommand, MessageRoomUser>();
            CreateMap<DeleteMessageRoomUserCommand, MessageRoomUser>();

            CreateMap<CreateMessageUsersStatusCommand, MessageUsersStatus>();
            CreateMap<EditMessageUsersStatusCommand, MessageUsersStatus>();
            CreateMap<DeleteMessageUsersStatusCommand, MessageUsersStatus>();

            CreateMap<CreateSchedulerActionCommand, SchedulerAction>();
            CreateMap<EditSchedulerActionCommand, SchedulerAction>();
            CreateMap<DeleteSchedulerActionCommand, SchedulerAction>();

            CreateMap<CreateSchedulerActionPlanCommand, SchedulerActionPlan>();
            CreateMap<EditSchedulerActionPlanCommand, SchedulerActionPlan>();
            CreateMap<DeleteSchedulerActionPlanCommand, SchedulerActionPlan>();

            CreateMap<CreateSchedulerPlanCommand, SchedulerPlan>();
            CreateMap<EditSchedulerPlanCommand, SchedulerPlan>();
            CreateMap<DeleteSchedulerPlanCommand, SchedulerPlan>();

            CreateMap<CreateSupportTicketingMessageCommand, SupportTicketingMessage>();
            CreateMap<EditSupportTicketingMessageCommand, SupportTicketingMessage>();
            CreateMap<DeleteSupportTicketingMessageCommand, SupportTicketingMessage>();

            CreateMap<CreateSupportTicketingRoomCommand, SupportTicketingRoom>();
            CreateMap<EditSupportTicketingRoomCommand, SupportTicketingRoom>();
            CreateMap<DeleteSupportTicketingRoomCommand, SupportTicketingRoom>();

            CreateMap<CreateSupportTicketingSupporterCommand, SupportTicketingSupporter>();
            CreateMap<EditSupportTicketingSupporterCommand, SupportTicketingSupporter>();
            CreateMap<DeleteSupportTicketingSupporterCommand, SupportTicketingSupporter>();

            CreateMap<CreateSupportTicketingSupporterAccessCommand, SupportTicketingSupporterAccess>();
            CreateMap<EditSupportTicketingSupporterAccessCommand, SupportTicketingSupporterAccess>();
            CreateMap<DeleteSupportTicketingSupporterAccessCommand, SupportTicketingSupporterAccess>();

            CreateMap<CreateSupportTicketingTypeCommand, SupportTicketingType>();
            CreateMap<EditSupportTicketingTypeCommand, SupportTicketingType>();
            CreateMap<DeleteSupportTicketingTypeCommand, SupportTicketingType>();

            CreateMap<CreateSystemAttachmentCommand, SystemAttachment>();
            CreateMap<EditSystemAttachmentCommand, SystemAttachment>();
            CreateMap<DeleteSystemAttachmentCommand, SystemAttachment>();

            CreateMap<CreateSystemCompanyCommand, SystemCompany>();
            CreateMap<EditSystemCompanyCommand, SystemCompany>();
            CreateMap<DeleteSystemCompanyCommand, SystemCompany>();

            CreateMap<CreateSystemRoleCommand, ApplicationRole>();
            CreateMap<EditSystemRoleCommand, ApplicationRole>();
            CreateMap<DeleteSystemRoleCommand, ApplicationRole>();

            CreateMap<CreateSystemUserCommand, ApplicationUser>();
            CreateMap<EditSystemUserCommand, ApplicationUser>();
            CreateMap<DeleteSystemUserCommand, ApplicationUser>();

            CreateMap<CreateSystemCompanyMailSettingCommand, SystemCompanyMailSetting>();
            CreateMap<EditSystemCompanyMailSettingCommand, SystemCompanyMailSetting>();
            CreateMap<DeleteSystemCompanyMailSettingCommand, SystemCompanyMailSetting>();

            CreateMap<CreateSystemCompanySmsSettingCommand, SystemCompanySmsSetting>();
            CreateMap<EditSystemCompanySmsSettingCommand, SystemCompanySmsSetting>();
            CreateMap<DeleteSystemCompanySmsSettingCommand, SystemCompanySmsSetting>();

            CreateMap<CreateSystemCompanySmsTemplateCommand, SystemCompanySmsTemplate>();
            CreateMap<EditSystemCompanySmsTemplateCommand, SystemCompanySmsTemplate>();
            CreateMap<DeleteSystemCompanySmsTemplateCommand, SystemCompanySmsTemplate>();

            CreateMap<CreateSystemColumnCommand, SystemColumn>();
            CreateMap<EditSystemColumnCommand, SystemColumn>();
            CreateMap<DeleteSystemColumnCommand, SystemColumn>();

            CreateMap<CreateSystemEnumCommand, SystemEnum>();
            CreateMap<EditSystemEnumCommand, SystemEnum>();
            CreateMap<DeleteSystemEnumCommand, SystemEnum>();

            CreateMap<CreateSystemDatabaseViewCommand, SystemDatabaseView>();
            CreateMap<EditSystemDatabaseViewCommand, SystemDatabaseView>();
            CreateMap<DeleteSystemDatabaseViewCommand, SystemDatabaseView>();

            CreateMap<CreateSystemEnumValueCommand, SystemEnumValue>();
            CreateMap<EditSystemEnumValueCommand, SystemEnumValue>();
            CreateMap<DeleteSystemEnumValueCommand, SystemEnumValue>();

            CreateMap<CreateSystemSubModuleCommand, SystemSubModule>();
            CreateMap<EditSystemSubModuleCommand, SystemSubModule>();
            CreateMap<DeleteSystemSubModuleCommand, SystemSubModule>();

            CreateMap<CreateSystemModuleCommand, SystemModule>();
            CreateMap<EditSystemModuleCommand, SystemModule>();
            CreateMap<DeleteSystemModuleCommand, SystemModule>();

            CreateMap<CreateSystemNavigationMapCommand, SystemNavigationMap>();
            CreateMap<EditSystemNavigationMapCommand, SystemNavigationMap>();
            CreateMap<DeleteSystemNavigationMapCommand, SystemNavigationMap>();

            CreateMap<CreateSystemNavigationMapIconGalleryCommand, SystemNavigationMapIconGallery>();
            CreateMap<EditSystemNavigationMapIconGalleryCommand, SystemNavigationMapIconGallery>();
            CreateMap<DeleteSystemNavigationMapIconGalleryCommand, SystemNavigationMapIconGallery>();

            CreateMap<CreateSystemNavigationMapTypeCommand, SystemNavigationMapType>();
            CreateMap<EditSystemNavigationMapTypeCommand, SystemNavigationMapType>();
            CreateMap<DeleteSystemNavigationMapTypeCommand, SystemNavigationMapType>();

            CreateMap<CreateSystemReportConnectionCommand, SystemReportConnection>();
            CreateMap<EditSystemReportConnectionCommand, SystemReportConnection>();
            CreateMap<DeleteSystemReportConnectionCommand, SystemReportConnection>();
            CreateMap<CreateSystemReportConnectionCustomCommand, SystemReportConnection>();
            CreateMap<EditSystemReportConnectionCustomCommand, SystemReportConnection>();

            CreateMap<CreateSystemReportDataParameterCommand, SystemReportDataParameter>();
            CreateMap<EditSystemReportDataParameterCommand, SystemReportDataParameter>();
            CreateMap<DeleteSystemReportDataParameterCommand, SystemReportDataParameter>();

            CreateMap<CreateSystemReportDataParameterSystemicValueCommand, SystemReportDataParameterSystemicValue>();
            CreateMap<EditSystemReportDataParameterSystemicValueCommand, SystemReportDataParameterSystemicValue>();
            CreateMap<DeleteSystemReportDataParameterSystemicValueCommand, SystemReportDataParameterSystemicValue>();

            CreateMap<CreateSystemReportListParameterCommand, SystemReportListParameter>();
            CreateMap<EditSystemReportListParameterCommand, SystemReportListParameter>();
            CreateMap<DeleteSystemReportListParameterCommand, SystemReportListParameter>();

            CreateMap<CreateSystemReportListParameterDetailCommand, SystemReportListParameterDetail>();
            CreateMap<EditSystemReportListParameterDetailCommand, SystemReportListParameterDetail>();
            CreateMap<DeleteSystemReportListParameterDetailCommand, SystemReportListParameterDetail>();
            CreateMap<CreateSystemReportListParameterDetailWithTranslateCommand, SystemReportListParameterDetail>();
            CreateMap<EditSystemReportListParameterDetailWithTranslateCommand, SystemReportListParameterDetail>();

            CreateMap<CreateSystemReportParameterCommand, SystemReportParameter>();
            CreateMap<EditSystemReportParameterCommand, SystemReportParameter>();
            CreateMap<DeleteSystemReportParameterCommand, SystemReportParameter>();
            CreateMap<CreateSystemReportParameterWithTranslateCommand, SystemReportParameter>();
            CreateMap<EditSystemReportParameterWithTranslateCommand, SystemReportParameter>();

            CreateMap<CreateSystemReportQueryDataCommand, SystemReportQueryData>();
            CreateMap<EditSystemReportQueryDataCommand, SystemReportQueryData>();
            CreateMap<DeleteSystemReportQueryDataCommand, SystemReportQueryData>();

            CreateMap<CreateSystemReportCommand, SystemReport>();
            CreateMap<EditSystemReportCommand, SystemReport>();
            CreateMap<DeleteSystemReportCommand, SystemReport>();

            CreateMap<CreateSystemFunctionCommand, SystemFunction>();
            CreateMap<EditSystemFunctionCommand, SystemFunction>();
            CreateMap<DeleteSystemFunctionCommand, SystemFunction>();

            CreateMap<CreateSystemFunctionModelCommand, SystemFunctionModel>();
            CreateMap<EditSystemFunctionModelCommand, SystemFunctionModel>();
            CreateMap<DeleteSystemFunctionModelCommand, SystemFunctionModel>();

            CreateMap<CreateSystemMailCommand, SystemMail>();
            CreateMap<EditSystemMailCommand, SystemMail>();
            CreateMap<DeleteSystemMailCommand, SystemMail>();

            CreateMap<CreateSystemModelCommand, SystemModel>();
            CreateMap<EditSystemModelCommand, SystemModel>();
            CreateMap<DeleteSystemModelCommand, SystemModel>();

            CreateMap<CreateSystemModelPropertyCommand, SystemModelProperty>();
            CreateMap<EditSystemModelPropertyCommand, SystemModelProperty>();
            CreateMap<DeleteSystemModelPropertyCommand, SystemModelProperty>();

            CreateMap<CreateSystemSearchModelPropertyCommand, SystemSearchModelProperty>();
            CreateMap<EditSystemSearchModelPropertyCommand, SystemSearchModelProperty>();
            CreateMap<DeleteSystemSearchModelPropertyCommand, SystemSearchModelProperty>();

            CreateMap<CreateSystemSearchModelCommand, SystemSearchModel>();
            CreateMap<EditSystemSearchModelCommand, SystemSearchModel>();
            CreateMap<DeleteSystemSearchModelCommand, SystemSearchModel>();

            CreateMap<CreateSystemHelpCommand, SystemHelp>();
            CreateMap<EditSystemHelpCommand, SystemHelp>();
            CreateMap<DeleteSystemHelpCommand, SystemHelp>();

            CreateMap<CreateSystemLanguageCommand, SystemLanguage>();
            CreateMap<EditSystemLanguageCommand, SystemLanguage>();
            CreateMap<DeleteSystemLanguageCommand, SystemLanguage>();

            CreateMap<CreateSystemLoginSliderCommand, SystemLoginSlider>();
            CreateMap<EditSystemLoginSliderCommand, SystemLoginSlider>();
            CreateMap<DeleteSystemLoginSliderCommand, SystemLoginSlider>();

            CreateMap<CreateSystemRouteCommand, SystemRoute>();
            CreateMap<EditSystemRouteCommand, SystemRoute>();
            CreateMap<DeleteSystemRouteCommand, SystemRoute>();

            CreateMap<CreateSystemSecurityRolePermissionCommand, SystemSecurityRolePermission>();
            CreateMap<EditSystemSecurityRolePermissionCommand, SystemSecurityRolePermission>();
            CreateMap<DeleteSystemSecurityRolePermissionCommand, SystemSecurityRolePermission>();

            CreateMap<CreateSystemSecurityRolePermissionTypeCommand, SystemSecurityRolePermissionType>();
            CreateMap<EditSystemSecurityRolePermissionTypeCommand, SystemSecurityRolePermissionType>();
            CreateMap<DeleteSystemSecurityRolePermissionTypeCommand, SystemSecurityRolePermissionType>();

            CreateMap<CreateSystemSecurityUserPermissionTypeCommand, SystemSecurityUserPermissionType>();
            CreateMap<EditSystemSecurityUserPermissionTypeCommand, SystemSecurityUserPermissionType>();
            CreateMap<DeleteSystemSecurityUserPermissionTypeCommand, SystemSecurityUserPermissionType>();

            CreateMap<CreateSystemSecurityUserPermissionCommand, SystemSecurityUserPermission>();
            CreateMap<EditSystemSecurityUserPermissionCommand, SystemSecurityUserPermission>();
            CreateMap<DeleteSystemSecurityUserPermissionCommand, SystemSecurityUserPermission>();

            CreateMap<CreateSystemTranslateCommand, SystemTranslate>();
            CreateMap<EditSystemTranslateCommand, SystemTranslate>();
            CreateMap<DeleteSystemTranslateCommand, SystemTranslate>();

            CreateMap<CreateWorkflowInfoCommand, WorkflowInfo>();
            CreateMap<EditWorkflowInfoCommand, WorkflowInfo>();
            CreateMap<DeleteWorkflowInfoCommand, WorkflowInfo>();

            CreateMap<CreateWorkflowMessageCommand, WorkflowMessage>();
            CreateMap<EditWorkflowMessageCommand, WorkflowMessage>();
            CreateMap<DeleteWorkflowMessageCommand, WorkflowMessage>();

            CreateMap<CreateWorkflowMessageCategoryCommand, WorkflowMessageCategory>();
            CreateMap<EditWorkflowMessageCategoryCommand, WorkflowMessageCategory>();
            CreateMap<DeleteWorkflowMessageCategoryCommand, WorkflowMessageCategory>();

            CreateMap<CreateWorkflowStepCommand, WorkflowStep>();
            CreateMap<EditWorkflowStepCommand, WorkflowStep>();
            CreateMap<DeleteWorkflowStepCommand, WorkflowStep>();

            CreateMap<CreateWorkflowStepDataCommand, WorkflowStepData>();
            CreateMap<EditWorkflowStepDataCommand, WorkflowStepData>();
            CreateMap<DeleteWorkflowStepDataCommand, WorkflowStepData>();

            CreateMap<CreateWorkflowProcessTemplateCommand, WorkflowProcessTemplate>();
            CreateMap<EditWorkflowProcessTemplateCommand, WorkflowProcessTemplate>();
            CreateMap<DeleteWorkflowProcessTemplateCommand, WorkflowProcessTemplate>();
        }
    }
}
