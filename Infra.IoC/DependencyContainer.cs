using MediatR;
using MES.Application.Interfaces.Helpers;
using MES.Application.Interfaces.Message;
using MES.Application.Interfaces.Scheduler;
using MES.Application.Interfaces.SupportTicketing;
using MES.Application.Interfaces.System;
using MES.Application.Interfaces.Workflow;
using MES.Application.Interfaces.WorkflowProcess;
using MES.Application.Library.GlobalSearch;
using MES.Application.Library.Localizer;
using MES.Application.Library.LuckySheet;
using MES.Application.Library.Models;
using MES.Application.Library.ModelValidator;
using MES.Application.Library.PresentationNotifier;
using MES.Application.Library.WhereClauseBuilder;
using MES.Application.Services.Helpers;
using MES.Application.Services.Message;
using MES.Application.Services.Scheduler;
using MES.Application.Services.SupportTicketing;
using MES.Application.Services.System;
using MES.Application.Services.Workflow;
using MES.Application.Services.WorkflowProcess;
using MES.Application.Web.Interfaces;
using MES.Application.Web.Services;
using MES.Domain.Base.Interfaces;
using MES.Domain.CommandHandlers.Message.Message;
using MES.Domain.CommandHandlers.Message.Message.Custom;
using MES.Domain.CommandHandlers.Message.MessageGroup;
using MES.Domain.CommandHandlers.Message.MessageGroup.Custom;
using MES.Domain.CommandHandlers.Message.MessageRecipient;
using MES.Domain.CommandHandlers.Message.MessageRoom;
using MES.Domain.CommandHandlers.Message.MessageRoom.Custom;
using MES.Domain.CommandHandlers.Message.MessageRoomUser;
using MES.Domain.CommandHandlers.Message.MessageRoomUser.Custom;
using MES.Domain.CommandHandlers.Message.MessageUsersStatus;
using MES.Domain.CommandHandlers.Scheduler.SchedulerAction;
using MES.Domain.CommandHandlers.Scheduler.SchedulerAction.Custom;
using MES.Domain.CommandHandlers.Scheduler.SchedulerActionPlan;
using MES.Domain.CommandHandlers.Scheduler.SchedulerPlan;
using MES.Domain.CommandHandlers.Scheduler.SchedulerPlan.Custom;
using MES.Domain.CommandHandlers.SupportTicketing.SupportTicketingMessage;
using MES.Domain.CommandHandlers.SupportTicketing.SupportTicketingRoom;
using MES.Domain.CommandHandlers.SupportTicketing.SupportTicketingRoom.Custom;
using MES.Domain.CommandHandlers.SupportTicketing.SupportTicketingSupporter;
using MES.Domain.CommandHandlers.SupportTicketing.SupportTicketingSupporter.Custom;
using MES.Domain.CommandHandlers.SupportTicketing.SupportTicketingSupporterAccess;
using MES.Domain.CommandHandlers.SupportTicketing.SupportTicketingType;
using MES.Domain.CommandHandlers.SupportTicketing.SupportTicketingType.Custom;
using MES.Domain.CommandHandlers.System.SystemAttachment;
using MES.Domain.CommandHandlers.System.SystemCompany;
using MES.Domain.CommandHandlers.System.SystemCompanyMailSetting;
using MES.Domain.CommandHandlers.System.SystemCompanySmsSetting;
using MES.Domain.CommandHandlers.System.SystemCompanySmsTemplate;
using MES.Domain.CommandHandlers.System.SystemDatabaseView;
using MES.Domain.CommandHandlers.System.SystemEnum;
using MES.Domain.CommandHandlers.System.SystemEnumValue;
using MES.Domain.CommandHandlers.System.SystemFunction;
using MES.Domain.CommandHandlers.System.SystemFunction.Custom;
using MES.Domain.CommandHandlers.System.SystemFunctionModel;
using MES.Domain.CommandHandlers.System.SystemHelp;
using MES.Domain.CommandHandlers.System.SystemHelp.Custom;
using MES.Domain.CommandHandlers.System.SystemLanguage;
using MES.Domain.CommandHandlers.System.SystemLoginSlider;
using MES.Domain.CommandHandlers.System.SystemMail;
using MES.Domain.CommandHandlers.System.SystemModel;
using MES.Domain.CommandHandlers.System.SystemModelProperty;
using MES.Domain.CommandHandlers.System.SystemModule;
using MES.Domain.CommandHandlers.System.SystemNavigationMap;
using MES.Domain.CommandHandlers.System.SystemNavigationMap.Custom;
using MES.Domain.CommandHandlers.System.SystemNavigationMapIconGallery;
using MES.Domain.CommandHandlers.System.SystemNavigationMapType;
using MES.Domain.CommandHandlers.System.SystemReport;
using MES.Domain.CommandHandlers.System.SystemReport.Custom;
using MES.Domain.CommandHandlers.System.SystemReportConnection;
using MES.Domain.CommandHandlers.System.SystemReportConnection.Custom;
using MES.Domain.CommandHandlers.System.SystemReportDataParameter;
using MES.Domain.CommandHandlers.System.SystemReportDataParameterSystemicValue;
using MES.Domain.CommandHandlers.System.SystemReportListParameter;
using MES.Domain.CommandHandlers.System.SystemReportListParameterDetail;
using MES.Domain.CommandHandlers.System.SystemReportListParameterDetail.Custom;
using MES.Domain.CommandHandlers.System.SystemReportParameter;
using MES.Domain.CommandHandlers.System.SystemReportParameter.Custom;
using MES.Domain.CommandHandlers.System.SystemReportQueryData;
using MES.Domain.CommandHandlers.System.SystemRole;
using MES.Domain.CommandHandlers.System.SystemRoute;
using MES.Domain.CommandHandlers.System.SystemSearchModel;
using MES.Domain.CommandHandlers.System.SystemSearchModelProperty;
using MES.Domain.CommandHandlers.System.SystemSecurityRolePermission;
using MES.Domain.CommandHandlers.System.SystemSecurityRolePermissionType;
using MES.Domain.CommandHandlers.System.SystemSecurityRolePermissionType.Custom;
using MES.Domain.CommandHandlers.System.SystemSecurityUserPermission;
using MES.Domain.CommandHandlers.System.SystemSecurityUserPermission.Custom;
using MES.Domain.CommandHandlers.System.SystemSecurityUserPermissionType;
using MES.Domain.CommandHandlers.System.SystemSecurityUserPermissionType.Custom;
using MES.Domain.CommandHandlers.System.SystemSubModule;
using MES.Domain.CommandHandlers.System.SystemTranslate;
using MES.Domain.CommandHandlers.System.SystemTranslate.Custom;
using MES.Domain.CommandHandlers.System.SystemUser;
using MES.Domain.CommandHandlers.Workflow.WorkflowInfo;
using MES.Domain.CommandHandlers.Workflow.WorkflowInfo.Custom;
using MES.Domain.CommandHandlers.Workflow.WorkflowMessage;
using MES.Domain.CommandHandlers.Workflow.WorkflowMessage.Custom;
using MES.Domain.CommandHandlers.Workflow.WorkflowMessageCategory;
using MES.Domain.CommandHandlers.Workflow.WorkflowRecipient;
using MES.Domain.CommandHandlers.Workflow.WorkflowRecipient.Custom;
using MES.Domain.CommandHandlers.Workflow.WorkflowStep;
using MES.Domain.CommandHandlers.Workflow.WorkflowStep.Custom;
using MES.Domain.CommandHandlers.Workflow.WorkflowStepData;
using MES.Domain.CommandHandlers.Workflow.WorkflowTempInfo;
using MES.Domain.CommandHandlers.WorkflowProcess.WorkflowProcessTemplate;
using MES.Domain.Commands.Message.Message;
using MES.Domain.Commands.Message.Message.Custom;
using MES.Domain.Commands.Message.MessageGroup;
using MES.Domain.Commands.Message.MessageGroup.Custom;
using MES.Domain.Commands.Message.MessageRecipient;
using MES.Domain.Commands.Message.MessageRoom;
using MES.Domain.Commands.Message.MessageRoom.Custom;
using MES.Domain.Commands.Message.MessageRoomUser;
using MES.Domain.Commands.Message.MessageRoomUser.Custom;
using MES.Domain.Commands.Message.MessageUsersStatus;
using MES.Domain.Commands.Scheduler.SchedulerAction;
using MES.Domain.Commands.Scheduler.SchedulerAction.Custom;
using MES.Domain.Commands.Scheduler.SchedulerActionPlan;
using MES.Domain.Commands.Scheduler.SchedulerPlan;
using MES.Domain.Commands.Scheduler.SchedulerPlan.Custom;
using MES.Domain.Commands.SupportTicketing.SupportTicketingMessage;
using MES.Domain.Commands.SupportTicketing.SupportTicketingRoom;
using MES.Domain.Commands.SupportTicketing.SupportTicketingRoom.Custom;
using MES.Domain.Commands.SupportTicketing.SupportTicketingSupporter;
using MES.Domain.Commands.SupportTicketing.SupportTicketingSupporter.Custom;
using MES.Domain.Commands.SupportTicketing.SupportTicketingSupporterAccess;
using MES.Domain.Commands.SupportTicketing.SupportTicketingType;
using MES.Domain.Commands.SupportTicketing.SupportTicketingType.Custom;
using MES.Domain.Commands.System.SystemAttachment;
using MES.Domain.Commands.System.SystemCompany;
using MES.Domain.Commands.System.SystemCompanyMailSetting;
using MES.Domain.Commands.System.SystemCompanySmsSetting;
using MES.Domain.Commands.System.SystemCompanySmsTemplate;
using MES.Domain.Commands.System.SystemDatabaseView;
using MES.Domain.Commands.System.SystemEnum;
using MES.Domain.Commands.System.SystemEnumValue;
using MES.Domain.Commands.System.SystemFunction;
using MES.Domain.Commands.System.SystemFunction.Custom;
using MES.Domain.Commands.System.SystemFunctionModel;
using MES.Domain.Commands.System.SystemHelp;
using MES.Domain.Commands.System.SystemHelp.Custom;
using MES.Domain.Commands.System.SystemLanguage;
using MES.Domain.Commands.System.SystemLoginSlider;
using MES.Domain.Commands.System.SystemMail;
using MES.Domain.Commands.System.SystemModel;
using MES.Domain.Commands.System.SystemModelProperty;
using MES.Domain.Commands.System.SystemModule;
using MES.Domain.Commands.System.SystemNavigationMap;
using MES.Domain.Commands.System.SystemNavigationMap.Custom;
using MES.Domain.Commands.System.SystemNavigationMapIconGallery;
using MES.Domain.Commands.System.SystemNavigationMapType;
using MES.Domain.Commands.System.SystemReport;
using MES.Domain.Commands.System.SystemReport.Custom;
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
using MES.Domain.Commands.System.SystemSecurityRolePermissionType.Custom;
using MES.Domain.Commands.System.SystemSecurityUserPermission;
using MES.Domain.Commands.System.SystemSecurityUserPermission.Custom;
using MES.Domain.Commands.System.SystemSecurityUserPermissionType;
using MES.Domain.Commands.System.SystemSecurityUserPermissionType.Custom;
using MES.Domain.Commands.System.SystemSubModule;
using MES.Domain.Commands.System.SystemTranslate;
using MES.Domain.Commands.System.SystemTranslate.Custom;
using MES.Domain.Commands.System.SystemUser;
using MES.Domain.Commands.Workflow.WorkflowInfo;
using MES.Domain.Commands.Workflow.WorkflowInfo.Custom;
using MES.Domain.Commands.Workflow.WorkflowMessage;
using MES.Domain.Commands.Workflow.WorkflowMessage.Custom;
using MES.Domain.Commands.Workflow.WorkflowMessageCategory;
using MES.Domain.Commands.Workflow.WorkflowRecipient;
using MES.Domain.Commands.Workflow.WorkflowRecipient.Custom;
using MES.Domain.Commands.Workflow.WorkflowStep;
using MES.Domain.Commands.Workflow.WorkflowStep.Custom;
using MES.Domain.Commands.Workflow.WorkflowStepData;
using MES.Domain.Commands.Workflow.WorkflowTempInfo;
using MES.Domain.Commands.WorkflowProcess.WorkflowProcessTemplate;
using MES.Domain.Core.Bus;
using MES.Domain.Interfaces;
using MES.Domain.Interfaces.Helpers;
using MES.Domain.Interfaces.Message;
using MES.Domain.Interfaces.Scheduler;
using MES.Domain.Interfaces.SupportTicketing;
using MES.Domain.Interfaces.System;
using MES.Domain.Interfaces.Workflow;
using MES.Domain.Interfaces.WorkflowProcess;
using MES.Infra.Bus;
using MES.Infra.Data.Base;
using MES.Infra.Data.Context;
using MES.Infra.Data.MongoClient.Services;
using MES.Infra.Data.Repository;
using MES.Infra.Data.Repository.Helpers;
using MES.Infra.Data.Repository.Message;
using MES.Infra.Data.Repository.Scheduler;
using MES.Infra.Data.Repository.SupportTicketing;
using MES.Infra.Data.Repository.System;
using MES.Infra.Data.Repository.Workflow;
using MES.Infra.Data.Repository.WorkflowProcess;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;

namespace MES.IoC
{

    public class DependencyContainer
    {
        public static void RegisterServices(IServiceCollection services)
        {
            //MongoDb Services
            services.AddSingleton<LogDetailService>();
            services.AddSingleton<LogMonitorService>();
            services.AddSingleton<SystemSubModuleMongoService>();
            services.AddSingleton<LogMonitorItemDetailService>();
            services.AddSingleton<EntityAddedLogDataService>();
            services.AddSingleton<EntityDeletedLogDataService>();
            services.AddSingleton<EntityModifiedLogDataService>();



            services.AddScoped<Func<ApplicationDbContext>>((provider) => () => provider.GetService<ApplicationDbContext>());
            services.AddScoped<DbFactory>();
            services.AddScoped<IUnitOfWork, UnitOfWork>();

            services.AddScoped<ILocalizer, Localizer>();
            services.AddScoped<IPresentationNotifier, PresentationNotifier>();

            services.AddScoped<IGlobalSearchService, GlobalSearchService>();
            services.AddScoped<IExecuteSqlRawAsyncRepository, ExecuteSqlRawAsyncRepository>();
            services.AddScoped<IExecuteSqlRawAsyncService, ExecuteSqlRawAsyncService>();
            services.AddScoped<IReadTranslates, ReadTranslates>();
            services.AddScoped<IMemoryCacheEntryUpdater, MemoryCacheEntryUpdater>();
            services.AddScoped<IModelStateValidator, ModelStateValidator>();
            services.AddSingleton<ILuckySheetService, LuckySheetService>();
            services.AddScoped<IWhereClauseBuilderService, WhereClauseBuilderService>();

            //Domain InMemoryBus MediatR
            services.AddScoped<IMediatorHandler, InMemoryBus>();

            //Domain Handlers
            services.AddScoped<IRequestHandler<CreateMessageCommand, List<PresentationNotifierModel>>, CreateMessageHandler>();
            services.AddScoped<IRequestHandler<EditMessageCommand, List<PresentationNotifierModel>>, EditMessageHandler>();
            services.AddScoped<IRequestHandler<DeleteMessageCommand, List<PresentationNotifierModel>>, DeleteMessageHandler>();
            services.AddScoped<IRequestHandler<SaveChatMessageCustomCommand, SaveChatMessageOutputModel>, SaveChatMessageHandler>();

            services.AddScoped<IRequestHandler<CreateMessageGroupCommand, List<PresentationNotifierModel>>, CreateMessageGroupHandler>();
            services.AddScoped<IRequestHandler<EditMessageGroupCommand, List<PresentationNotifierModel>>, EditMessageGroupHandler>();
            services.AddScoped<IRequestHandler<DeleteMessageGroupCommand, List<PresentationNotifierModel>>, DeleteMessageGroupHandler>();
            services.AddScoped<IRequestHandler<EditMessageGroupCustomCommand, List<PresentationNotifierModel>>, EditMessageGroupCustomHandler>();

            services.AddScoped<IRequestHandler<CreateMessageRecipientCommand, List<PresentationNotifierModel>>, CreateMessageRecipientHandler>();
            services.AddScoped<IRequestHandler<EditMessageRecipientCommand, List<PresentationNotifierModel>>, EditMessageRecipientHandler>();
            services.AddScoped<IRequestHandler<DeleteMessageRecipientCommand, List<PresentationNotifierModel>>, DeleteMessageRecipientHandler>();

            services.AddScoped<IRequestHandler<CreateMessageRoomCommand, List<PresentationNotifierModel>>, CreateMessageRoomHandler>();
            services.AddScoped<IRequestHandler<EditMessageRoomCommand, List<PresentationNotifierModel>>, EditMessageRoomHandler>();
            services.AddScoped<IRequestHandler<DeleteMessageRoomCommand, List<PresentationNotifierModel>>, DeleteMessageRoomHandler>();
            services.AddScoped<IRequestHandler<CreateRoomWithDependencyCommand, List<PresentationNotifierModel>>, CreateRoomWithDependencyHandler>();

            services.AddScoped<IRequestHandler<CreateMessageRoomUserCommand, List<PresentationNotifierModel>>, CreateMessageRoomUserHandler>();
            services.AddScoped<IRequestHandler<EditMessageRoomUserCommand, List<PresentationNotifierModel>>, EditMessageRoomUserHandler>();
            services.AddScoped<IRequestHandler<DeleteMessageRoomUserCommand, List<PresentationNotifierModel>>, DeleteMessageRoomUserHandler>();
            services.AddScoped<IRequestHandler<UpdateMessageRoomUserByValidToCommand, List<PresentationNotifierModel>>, UpdateMessageRoomUserByValidToHandler>();

            services.AddScoped<IRequestHandler<CreateMessageUsersStatusCommand, List<PresentationNotifierModel>>, CreateMessageUsersStatusHandler>();
            services.AddScoped<IRequestHandler<EditMessageUsersStatusCommand, List<PresentationNotifierModel>>, EditMessageUsersStatusHandler>();
            services.AddScoped<IRequestHandler<DeleteMessageUsersStatusCommand, List<PresentationNotifierModel>>, DeleteMessageUsersStatusHandler>();

            services.AddScoped<IRequestHandler<CreateSchedulerActionCommand, List<PresentationNotifierModel>>, CreateSchedulerActionHandler>();
            services.AddScoped<IRequestHandler<EditSchedulerActionCommand, List<PresentationNotifierModel>>, EditSchedulerActionHandler>();
            services.AddScoped<IRequestHandler<DeleteSchedulerActionCommand, List<PresentationNotifierModel>>, DeleteSchedulerActionHandler>();
            services.AddScoped<IRequestHandler<CreateSchedulerCustomCommand, List<PresentationNotifierModel>>, CreateSchedulerCustomHandler>();
            services.AddScoped<IRequestHandler<EditSchedulerCustomCommand, List<PresentationNotifierModel>>, EditSchedulerCustomHandler>();

            services.AddScoped<IRequestHandler<CreateSchedulerActionPlanCommand, List<PresentationNotifierModel>>, CreateSchedulerActionPlanHandler>();
            services.AddScoped<IRequestHandler<EditSchedulerActionPlanCommand, List<PresentationNotifierModel>>, EditSchedulerActionPlanHandler>();
            services.AddScoped<IRequestHandler<DeleteSchedulerActionPlanCommand, List<PresentationNotifierModel>>, DeleteSchedulerActionPlanHandler>();

            services.AddScoped<IRequestHandler<CreateSchedulerPlanCommand, List<PresentationNotifierModel>>, CreateSchedulerPlanHandler>();
            services.AddScoped<IRequestHandler<EditSchedulerPlanCommand, List<PresentationNotifierModel>>, EditSchedulerPlanHandler>();
            services.AddScoped<IRequestHandler<DeleteSchedulerPlanCommand, List<PresentationNotifierModel>>, DeleteSchedulerPlanHandler>();
            services.AddScoped<IRequestHandler<CreateSchedulerPlanCustomCommand, List<PresentationNotifierModel>>, CreateSchedulerPlanCustomHandler>();
            services.AddScoped<IRequestHandler<EditSchedulerPlanCustomCommand, List<PresentationNotifierModel>>, EditSchedulerPlanCustomHandler>();

            services.AddScoped<IRequestHandler<CreateSupportTicketingMessageCommand, List<PresentationNotifierModel>>, CreateSupportTicketingMessageHandler>();
            services.AddScoped<IRequestHandler<EditSupportTicketingMessageCommand, List<PresentationNotifierModel>>, EditSupportTicketingMessageHandler>();
            services.AddScoped<IRequestHandler<DeleteSupportTicketingMessageCommand, List<PresentationNotifierModel>>, DeleteSupportTicketingMessageHandler>();

            services.AddScoped<IRequestHandler<CreateSupportTicketingRoomCommand, List<PresentationNotifierModel>>, CreateSupportTicketingRoomHandler>();
            services.AddScoped<IRequestHandler<EditSupportTicketingRoomCommand, List<PresentationNotifierModel>>, EditSupportTicketingRoomHandler>();
            services.AddScoped<IRequestHandler<DeleteSupportTicketingRoomCommand, List<PresentationNotifierModel>>, DeleteSupportTicketingRoomHandler>();
            services.AddScoped<IRequestHandler<SaveNewTicketCommand, List<PresentationNotifierModel>>, SaveNewTicketHandler>();

            services.AddScoped<IRequestHandler<CreateSupportTicketingSupporterCommand, List<PresentationNotifierModel>>, CreateSupportTicketingSupporterHandler>();
            services.AddScoped<IRequestHandler<EditSupportTicketingSupporterCommand, List<PresentationNotifierModel>>, EditSupportTicketingSupporterHandler>();
            services.AddScoped<IRequestHandler<DeleteSupportTicketingSupporterCommand, List<PresentationNotifierModel>>, DeleteSupportTicketingSupporterHandler>();
            services.AddScoped<IRequestHandler<CreateSupportTicketingSupporterCustomCommand, List<PresentationNotifierModel>>, CreateSupportTicketingSupporterCustomHandler>();
            services.AddScoped<IRequestHandler<EditSupportTicketingSupporterCustomCommand, List<PresentationNotifierModel>>, EditSupportTicketingSupporterCustomHandler>();
            services.AddScoped<IRequestHandler<DropSupporterCommand, List<PresentationNotifierModel>>, DropSupporterHandler>();

            services.AddScoped<IRequestHandler<CreateSupportTicketingSupporterAccessCommand, List<PresentationNotifierModel>>, CreateSupportTicketingSupporterAccessHandler>();
            services.AddScoped<IRequestHandler<EditSupportTicketingSupporterAccessCommand, List<PresentationNotifierModel>>, EditSupportTicketingSupporterAccessHandler>();
            services.AddScoped<IRequestHandler<DeleteSupportTicketingSupporterAccessCommand, List<PresentationNotifierModel>>, DeleteSupportTicketingSupporterAccessHandler>();

            services.AddScoped<IRequestHandler<CreateSupportTicketingTypeCommand, List<PresentationNotifierModel>>, CreateSupportTicketingTypeHandler>();
            services.AddScoped<IRequestHandler<EditSupportTicketingTypeCommand, List<PresentationNotifierModel>>, EditSupportTicketingTypeHandler>();
            services.AddScoped<IRequestHandler<DeleteSupportTicketingTypeCommand, List<PresentationNotifierModel>>, DeleteSupportTicketingTypeHandler>();
            services.AddScoped<IRequestHandler<DropTypeCommand, List<PresentationNotifierModel>>, DropTypeHandler>();

            services.AddScoped<IRequestHandler<CreateSystemAttachmentCommand, List<PresentationNotifierModel>>, CreateSystemAttachmentHandler>();
            services.AddScoped<IRequestHandler<EditSystemAttachmentCommand, List<PresentationNotifierModel>>, EditSystemAttachmentHandler>();
            services.AddScoped<IRequestHandler<DeleteSystemAttachmentCommand, List<PresentationNotifierModel>>, DeleteSystemAttachmentHandler>();

            services.AddScoped<IRequestHandler<CreateSystemCompanyCommand, List<PresentationNotifierModel>>, CreateSystemCompanyHandler>();
            services.AddScoped<IRequestHandler<EditSystemCompanyCommand, List<PresentationNotifierModel>>, EditSystemCompanyHandler>();
            services.AddScoped<IRequestHandler<DeleteSystemCompanyCommand, List<PresentationNotifierModel>>, DeleteSystemCompanyHandler>();

            services.AddScoped<IRequestHandler<CreateSystemCompanyMailSettingCommand, List<PresentationNotifierModel>>, CreateSystemCompanyMailSettingHandler>();
            services.AddScoped<IRequestHandler<EditSystemCompanyMailSettingCommand, List<PresentationNotifierModel>>, EditSystemCompanyMailSettingHandler>();
            services.AddScoped<IRequestHandler<DeleteSystemCompanyMailSettingCommand, List<PresentationNotifierModel>>, DeleteSystemCompanyMailSettingHandler>();

            services.AddScoped<IRequestHandler<CreateSystemCompanySmsSettingCommand, List<PresentationNotifierModel>>, CreateSystemCompanySmsSettingHandler>();
            services.AddScoped<IRequestHandler<EditSystemCompanySmsSettingCommand, List<PresentationNotifierModel>>, EditSystemCompanySmsSettingHandler>();
            services.AddScoped<IRequestHandler<DeleteSystemCompanySmsSettingCommand, List<PresentationNotifierModel>>, DeleteSystemCompanySmsSettingHandler>();

            services.AddScoped<IRequestHandler<CreateSystemCompanySmsTemplateCommand, List<PresentationNotifierModel>>, CreateSystemCompanySmsTemplateHandler>();
            services.AddScoped<IRequestHandler<EditSystemCompanySmsTemplateCommand, List<PresentationNotifierModel>>, EditSystemCompanySmsTemplateHandler>();
            services.AddScoped<IRequestHandler<DeleteSystemCompanySmsTemplateCommand, List<PresentationNotifierModel>>, DeleteSystemCompanySmsTemplateHandler>();

            services.AddScoped<IRequestHandler<CreateSystemDatabaseViewCommand, List<PresentationNotifierModel>>, CreateSystemDatabaseViewHandler>();
            services.AddScoped<IRequestHandler<EditSystemDatabaseViewCommand, List<PresentationNotifierModel>>, EditSystemDatabaseViewHandler>();
            services.AddScoped<IRequestHandler<DeleteSystemDatabaseViewCommand, List<PresentationNotifierModel>>, DeleteSystemDatabaseViewHandler>();

            services.AddScoped<IRequestHandler<CreateSystemFunctionCommand, List<PresentationNotifierModel>>, CreateSystemFunctionHandler>();
            services.AddScoped<IRequestHandler<EditSystemFunctionCommand, List<PresentationNotifierModel>>, EditSystemFunctionHandler>();
            services.AddScoped<IRequestHandler<DeleteSystemFunctionCommand, List<PresentationNotifierModel>>, DeleteSystemFunctionHandler>();
            services.AddScoped<IRequestHandler<CreateSystemFunctionWithTranslateCommand, List<PresentationNotifierModel>>, CreateSystemFunctionWithTranslateHandler>();
            services.AddScoped<IRequestHandler<EditSystemFunctionWithTranslateCommand, List<PresentationNotifierModel>>, EditSystemFunctionWithTranslateHandler>();
            services.AddScoped<IRequestHandler<EditMassTranslationCommand, List<PresentationNotifierModel>>, EditMassTranslationHandler>();

            services.AddScoped<IRequestHandler<CreateSystemFunctionModelCommand, List<PresentationNotifierModel>>, CreateSystemFunctionModelHandler>();
            services.AddScoped<IRequestHandler<EditSystemFunctionModelCommand, List<PresentationNotifierModel>>, EditSystemFunctionModelHandler>();
            services.AddScoped<IRequestHandler<DeleteSystemFunctionModelCommand, List<PresentationNotifierModel>>, DeleteSystemFunctionModelHandler>();

            services.AddScoped<IRequestHandler<CreateSystemSubModuleCommand, List<PresentationNotifierModel>>, CreateSystemSubModuleHandler>();
            services.AddScoped<IRequestHandler<EditSystemSubModuleCommand, List<PresentationNotifierModel>>, EditSystemSubModuleHandler>();
            services.AddScoped<IRequestHandler<DeleteSystemSubModuleCommand, List<PresentationNotifierModel>>, DeleteSystemSubModuleHandler>();

            services.AddScoped<IRequestHandler<CreateSystemModuleCommand, List<PresentationNotifierModel>>, CreateSystemModuleHandler>();
            services.AddScoped<IRequestHandler<EditSystemModuleCommand, List<PresentationNotifierModel>>, EditSystemModuleHandler>();
            services.AddScoped<IRequestHandler<DeleteSystemModuleCommand, List<PresentationNotifierModel>>, DeleteSystemModuleHandler>();

            services.AddScoped<IRequestHandler<CreateSystemEnumCommand, List<PresentationNotifierModel>>, CreateSystemEnumHandler>();
            services.AddScoped<IRequestHandler<EditSystemEnumCommand, List<PresentationNotifierModel>>, EditSystemEnumHandler>();
            services.AddScoped<IRequestHandler<DeleteSystemEnumCommand, List<PresentationNotifierModel>>, DeleteSystemEnumHandler>();

            services.AddScoped<IRequestHandler<CreateSystemEnumValueCommand, List<PresentationNotifierModel>>, CreateSystemEnumValueHandler>();
            services.AddScoped<IRequestHandler<EditSystemEnumValueCommand, List<PresentationNotifierModel>>, EditSystemEnumValueHandler>();
            services.AddScoped<IRequestHandler<DeleteSystemEnumValueCommand, List<PresentationNotifierModel>>, DeleteSystemEnumValueHandler>();

            services.AddScoped<IRequestHandler<CreateSystemMailCommand, List<PresentationNotifierModel>>, CreateSystemMailHandler>();
            services.AddScoped<IRequestHandler<EditSystemMailCommand, List<PresentationNotifierModel>>, EditSystemMailHandler>();
            services.AddScoped<IRequestHandler<DeleteSystemMailCommand, List<PresentationNotifierModel>>, DeleteSystemMailHandler>();

            services.AddScoped<IRequestHandler<CreateSystemModelCommand, List<PresentationNotifierModel>>, CreateSystemModelHandler>();
            services.AddScoped<IRequestHandler<EditSystemModelCommand, List<PresentationNotifierModel>>, EditSystemModelHandler>();
            services.AddScoped<IRequestHandler<DeleteSystemModelCommand, List<PresentationNotifierModel>>, DeleteSystemModelHandler>();

            services.AddScoped<IRequestHandler<CreateSystemModelPropertyCommand, List<PresentationNotifierModel>>, CreateSystemModelPropertyHandler>();
            services.AddScoped<IRequestHandler<EditSystemModelPropertyCommand, List<PresentationNotifierModel>>, EditSystemModelPropertyHandler>();
            services.AddScoped<IRequestHandler<DeleteSystemModelPropertyCommand, List<PresentationNotifierModel>>, DeleteSystemModelPropertyHandler>();

            services.AddScoped<IRequestHandler<CreateSystemTranslateCommand, List<PresentationNotifierModel>>, CreateSystemTranslateHandler>();
            services.AddScoped<IRequestHandler<EditSystemTranslateCommand, List<PresentationNotifierModel>>, EditSystemTranslateHandler>();
            services.AddScoped<IRequestHandler<DeleteSystemTranslateCommand, List<PresentationNotifierModel>>, DeleteSystemTranslateHandler>();
            services.AddScoped<IRequestHandler<CreateSystemTranslateForNewLanguageCommand, List<PresentationNotifierModel>>, CreateSystemTranslateForNewLanguageHandler>();
            services.AddScoped<IRequestHandler<GroupAnnotationUpdateCommand, List<PresentationNotifierModel>>, GroupAnnotationUpdateHandler>();

            services.AddScoped<IRequestHandler<CreateSystemRouteCommand , List<PresentationNotifierModel>>, CreateSystemRouteHandler>();
            services.AddScoped<IRequestHandler<EditSystemRouteCommand, List<PresentationNotifierModel>>, EditSystemRouteHandler>();
            services.AddScoped<IRequestHandler<DeleteSystemRouteCommand, List<PresentationNotifierModel>>, DeleteSystemRouteHandler>();

            services.AddScoped<IRequestHandler<CreateSystemModuleCommand, List<PresentationNotifierModel>>, CreateSystemModuleHandler>();
            services.AddScoped<IRequestHandler<EditSystemModuleCommand, List<PresentationNotifierModel>>, EditSystemModuleHandler>();
            services.AddScoped<IRequestHandler<DeleteSystemModuleCommand, List<PresentationNotifierModel>>, DeleteSystemModuleHandler>();

            services.AddScoped<IRequestHandler<CreateSystemSubModuleCommand, List<PresentationNotifierModel>>, CreateSystemSubModuleHandler>();
            services.AddScoped<IRequestHandler<EditSystemSubModuleCommand, List<PresentationNotifierModel>>, EditSystemSubModuleHandler>();
            services.AddScoped<IRequestHandler<DeleteSystemSubModuleCommand, List<PresentationNotifierModel>>, DeleteSystemSubModuleHandler>();

            services.AddScoped<IRequestHandler<CreateSystemFunctionCommand, List<PresentationNotifierModel>>, CreateSystemFunctionHandler>();
            services.AddScoped<IRequestHandler<EditSystemFunctionCommand, List<PresentationNotifierModel>>, EditSystemFunctionHandler>();
            services.AddScoped<IRequestHandler<DeleteSystemFunctionCommand, List<PresentationNotifierModel>>, DeleteSystemFunctionHandler>();

            services.AddScoped<IRequestHandler<CreateSystemNavigationMapCommand, List<PresentationNotifierModel>>, CreateSystemNavigationMapHandler>();
            services.AddScoped<IRequestHandler<EditSystemNavigationMapCommand, List<PresentationNotifierModel>>, EditSystemNavigationMapHandler>();
            services.AddScoped<IRequestHandler<DeleteSystemNavigationMapCommand, List<PresentationNotifierModel>>, DeleteSystemNavigationMapHandler>();
            services.AddScoped<IRequestHandler<CreateSystemNavigationMapCustomCommand, List<PresentationNotifierModel>>, CreateSystemNavigationMapCustomHandler>();
            services.AddScoped<IRequestHandler<EditSystemNavigationMapCustomCommand, List<PresentationNotifierModel>>, EditSystemNavigationMapCustomHandler>();
            services.AddScoped<IRequestHandler<DeleteSystemNavigationMapCustomCommand, List<PresentationNotifierModel>>, DeleteSystemNavigationMapCustomHandler>();

            services.AddScoped<IRequestHandler<CreateSystemNavigationMapTypeCommand, List<PresentationNotifierModel>>, CreateSystemNavigationMapTypeHandler>();
            services.AddScoped<IRequestHandler<EditSystemNavigationMapTypeCommand, List<PresentationNotifierModel>>, EditSystemNavigationMapTypeHandler>();
            services.AddScoped<IRequestHandler<DeleteSystemNavigationMapTypeCommand, List<PresentationNotifierModel>>, DeleteSystemNavigationMapTypeHandler>();

            services.AddScoped<IRequestHandler<CreateSystemNavigationMapIconGalleryCommand, List<PresentationNotifierModel>>, CreateSystemNavigationMapIconGalleryHandler>();
            services.AddScoped<IRequestHandler<EditSystemNavigationMapIconGalleryCommand, List<PresentationNotifierModel>>, EditSystemNavigationMapIconGalleryHandler>();
            services.AddScoped<IRequestHandler<DeleteSystemNavigationMapIconGalleryCommand, List<PresentationNotifierModel>>, DeleteSystemNavigationMapIconGalleryHandler>();

            services.AddScoped<IRequestHandler<CreateSystemReportConnectionCommand, List<PresentationNotifierModel>>, CreateSystemReportConnectionHandler>();
            services.AddScoped<IRequestHandler<EditSystemReportConnectionCommand, List<PresentationNotifierModel>>, EditSystemReportConnectionHandler>();
            services.AddScoped<IRequestHandler<DeleteSystemReportConnectionCommand, List<PresentationNotifierModel>>, DeleteSystemReportConnectionHandler>();
            services.AddScoped<IRequestHandler<CreateSystemReportConnectionCustomCommand, List<PresentationNotifierModel>>, CreateSystemReportConnectionCustomHandler>();
            services.AddScoped<IRequestHandler<EditSystemReportConnectionCustomCommand, List<PresentationNotifierModel>>, EditSystemReportConnectionCustomHandler>();

            services.AddScoped<IRequestHandler<CreateSystemReportDataParameterCommand, List<PresentationNotifierModel>>, CreateSystemReportDataParameterHandler>();
            services.AddScoped<IRequestHandler<EditSystemReportDataParameterCommand, List<PresentationNotifierModel>>, EditSystemReportDataParameterHandler>();
            services.AddScoped<IRequestHandler<DeleteSystemReportDataParameterCommand, List<PresentationNotifierModel>>, DeleteSystemReportDataParameterHandler>();

            services.AddScoped<IRequestHandler<CreateSystemReportDataParameterSystemicValueCommand, List<PresentationNotifierModel>>, CreateSystemReportDataParameterSystemicValueHandler>();
            services.AddScoped<IRequestHandler<EditSystemReportDataParameterSystemicValueCommand, List<PresentationNotifierModel>>, EditSystemReportDataParameterSystemicValueHandler>();
            services.AddScoped<IRequestHandler<DeleteSystemReportDataParameterSystemicValueCommand, List<PresentationNotifierModel>>, DeleteSystemReportDataParameterSystemicValueHandler>();

            services.AddScoped<IRequestHandler<CreateSystemReportListParameterCommand, List<PresentationNotifierModel>>, CreateSystemReportListParameterHandler>();
            services.AddScoped<IRequestHandler<EditSystemReportListParameterCommand, List<PresentationNotifierModel>>, EditSystemReportListParameterHandler>();
            services.AddScoped<IRequestHandler<DeleteSystemReportListParameterCommand, List<PresentationNotifierModel>>, DeleteSystemReportListParameterHandler>();

            services.AddScoped<IRequestHandler<CreateSystemReportListParameterDetailCommand, List<PresentationNotifierModel>>, CreateSystemReportListParameterDetailHandler>();
            services.AddScoped<IRequestHandler<EditSystemReportListParameterDetailCommand, List<PresentationNotifierModel>>, EditSystemReportListParameterDetailHandler>();
            services.AddScoped<IRequestHandler<DeleteSystemReportListParameterDetailCommand, List<PresentationNotifierModel>>, DeleteSystemReportListParameterDetailHandler>();
            services.AddScoped<IRequestHandler<CreateSystemReportListParameterDetailWithTranslateCommand, List<PresentationNotifierModel>>, CreateSystemReportListParameterDetailWithTranslateHandler>();
            services.AddScoped<IRequestHandler<EditSystemReportListParameterDetailWithTranslateCommand, List<PresentationNotifierModel>>, EditSystemReportListParameterDetailWithTranslateHandler>();

            services.AddScoped<IRequestHandler<CreateSystemReportParameterCommand, List<PresentationNotifierModel>>, CreateSystemReportParameterHandler>();
            services.AddScoped<IRequestHandler<EditSystemReportParameterCommand, List<PresentationNotifierModel>>, EditSystemReportParameterHandler>();
            services.AddScoped<IRequestHandler<DeleteSystemReportParameterCommand, List<PresentationNotifierModel>>, DeleteSystemReportParameterHandler>();
            services.AddScoped<IRequestHandler<CreateSystemReportParameterWithTranslateCommand, List<PresentationNotifierModel>>, CreateSystemReportParameterWithTranslateHandler>();
            services.AddScoped<IRequestHandler<EditSystemReportParameterWithTranslateCommand, List<PresentationNotifierModel>>, EditSystemReportParameterWithTranslateHandler>();

            services.AddScoped<IRequestHandler<CreateSystemReportQueryDataCommand, List<PresentationNotifierModel>>, CreateSystemReportQueryDataHandler>();
            services.AddScoped<IRequestHandler<EditSystemReportQueryDataCommand, List<PresentationNotifierModel>>, EditSystemReportQueryDataHandler>();
            services.AddScoped<IRequestHandler<DeleteSystemReportQueryDataCommand, List<PresentationNotifierModel>>, DeleteSystemReportQueryDataHandler>();

            services.AddScoped<IRequestHandler<CreateSystemReportCommand, List<PresentationNotifierModel>>, CreateSystemReportHandler>();
            services.AddScoped<IRequestHandler<EditSystemReportCommand, List<PresentationNotifierModel>>, EditSystemReportHandler>();
            services.AddScoped<IRequestHandler<DeleteSystemReportCommand, List<PresentationNotifierModel>>, DeleteSystemReportHandler>();
            services.AddScoped<IRequestHandler<CreateSystemReportCustomCommand, List<PresentationNotifierModel>>, CreateSystemReportCustomHandler>();
            services.AddScoped<IRequestHandler<EditSystemReportCustomCommand, List<PresentationNotifierModel>>, EditSystemReportCustomHandler>();
            services.AddScoped<IRequestHandler<CopySystemReportCommand, List<PresentationNotifierModel>>, CopySystemReportHandler>();
            services.AddScoped<IRequestHandler<CreateSystemReportNavigationMapCommand, List<PresentationNotifierModel>>, CreateSystemReportNavigationMapHandler>();

            services.AddScoped<IRequestHandler<CreateSystemSecurityRolePermissionCommand, List<PresentationNotifierModel>>, CreateSystemSecurityRolePermissionHandler>();
            services.AddScoped<IRequestHandler<EditSystemSecurityRolePermissionCommand, List<PresentationNotifierModel>>, EditSystemSecurityRolePermissionHandler>();
            services.AddScoped<IRequestHandler<DeleteSystemSecurityRolePermissionCommand, List<PresentationNotifierModel>>, DeleteSystemSecurityRolePermissionHandler>();

            services.AddScoped<IRequestHandler<CreateSystemSecurityUserPermissionCommand, List<PresentationNotifierModel>>, CreateSystemSecurityUserPermissionHandler>();
            services.AddScoped<IRequestHandler<EditSystemSecurityUserPermissionCommand, List<PresentationNotifierModel>>, EditSystemSecurityUserPermissionHandler>();
            services.AddScoped<IRequestHandler<DeleteSystemSecurityUserPermissionCommand, List<PresentationNotifierModel>>, DeleteSystemSecurityUserPermissionHandler>();
            services.AddScoped<IRequestHandler<CreateSecurityUserPermissionDefaultsForUserCommand, List<PresentationNotifierModel>>, CreateSecurityUserPermissionDefaultsForUserHandler>();

            services.AddScoped<IRequestHandler<CreateSystemSecurityUserPermissionTypeCommand, List<PresentationNotifierModel>>, CreateSystemSecurityUserPermissionTypeHandler>();
            services.AddScoped<IRequestHandler<EditSystemSecurityUserPermissionTypeCommand, List<PresentationNotifierModel>>, EditSystemSecurityUserPermissionTypeHandler>();
            services.AddScoped<IRequestHandler<DeleteSystemSecurityUserPermissionTypeCommand, List<PresentationNotifierModel>>, DeleteSystemSecurityUserPermissionTypeHandler>();
            services.AddScoped<IRequestHandler<DeleteUserPermissionTypeByPermissionIdListCommand, List<PresentationNotifierModel>>, DeleteUserPermissionTypeByPermissionIdListHandler>();
            services.AddScoped<IRequestHandler<EditUserPermissionsCommand, List<PresentationNotifierModel>>, EditUserPermissionsHandler>();

            services.AddScoped<IRequestHandler<CreateSystemSecurityRolePermissionTypeCommand, List<PresentationNotifierModel>>, CreateSystemSecurityRolePermissionTypeHandler>();
            services.AddScoped<IRequestHandler<EditSystemSecurityRolePermissionTypeCommand, List<PresentationNotifierModel>>, EditSystemSecurityRolePermissionTypeHandler>();
            services.AddScoped<IRequestHandler<DeleteSystemSecurityRolePermissionTypeCommand, List<PresentationNotifierModel>>, DeleteSystemSecurityRolePermissionTypeHandler>();
            services.AddScoped<IRequestHandler<DeleteRolePermissionTypeByPermissionIdListCommand, List<PresentationNotifierModel>>, DeleteRolePermissionTypeByPermissionIdListHandler>();
            services.AddScoped<IRequestHandler<EditRolePermissionsCommand, List<PresentationNotifierModel>>, EditRolePermissionsHandler>();

            services.AddScoped<IRequestHandler<CreateSystemSearchModelCommand, List<PresentationNotifierModel>>, CreateSystemSearchModelHandler>();
            services.AddScoped<IRequestHandler<EditSystemSearchModelCommand, List<PresentationNotifierModel>>, EditSystemSearchModelHandler>();
            services.AddScoped<IRequestHandler<DeleteSystemSearchModelCommand, List<PresentationNotifierModel>>, DeleteSystemSearchModelHandler>();

            services.AddScoped<IRequestHandler<CreateSystemSearchModelPropertyCommand, List<PresentationNotifierModel>>, CreateSystemSearchModelPropertyHandler>();
            services.AddScoped<IRequestHandler<EditSystemSearchModelPropertyCommand, List<PresentationNotifierModel>>, EditSystemSearchModelPropertyHandler>();
            services.AddScoped<IRequestHandler<DeleteSystemSearchModelPropertyCommand, List<PresentationNotifierModel>>, DeleteSystemSearchModelPropertyHandler>();

            services.AddScoped<IRequestHandler<CreateSystemLanguageCommand, List<PresentationNotifierModel>>, CreateSystemLanguageHandler>();
            services.AddScoped<IRequestHandler<EditSystemLanguageCommand, List<PresentationNotifierModel>>, EditSystemLanguageHandler>();
            services.AddScoped<IRequestHandler<DeleteSystemLanguageCommand, List<PresentationNotifierModel>>, DeleteSystemLanguageHandler>();

            services.AddScoped<IRequestHandler<CreateSystemLoginSliderCommand, List<PresentationNotifierModel>>, CreateSystemLoginSliderHandler>();
            services.AddScoped<IRequestHandler<EditSystemLoginSliderCommand, List<PresentationNotifierModel>>, EditSystemLoginSliderHandler>();
            services.AddScoped<IRequestHandler<DeleteSystemLoginSliderCommand, List<PresentationNotifierModel>>, DeleteSystemLoginSliderHandler>();

            services.AddScoped<IRequestHandler<CreateSystemHelpCommand, List<PresentationNotifierModel>>, CreateSystemHelpHandler>();
            services.AddScoped<IRequestHandler<EditSystemHelpCommand, List<PresentationNotifierModel>>, EditSystemHelpHandler>();
            services.AddScoped<IRequestHandler<DeleteSystemHelpCommand, List<PresentationNotifierModel>>, DeleteSystemHelpHandler>();
            services.AddScoped<IRequestHandler<CreateSystemHelpCustomCommand, List<PresentationNotifierModel>>, CreateSystemHelpCustomHandler>();

            services.AddScoped<IRequestHandler<CreateSystemRoleCommand, List<PresentationNotifierModel>>, CreateSystemRoleHandler>();
            services.AddScoped<IRequestHandler<EditSystemRoleCommand, List<PresentationNotifierModel>>, EditSystemRoleHandler>();
            services.AddScoped<IRequestHandler<DeleteSystemRoleCommand, List<PresentationNotifierModel>>, DeleteSystemRoleHandler>();

            services.AddScoped<IRequestHandler<CreateSystemUserCommand, List<PresentationNotifierModel>>, CreateSystemUserHandler>();
            services.AddScoped<IRequestHandler<EditSystemUserCommand, List<PresentationNotifierModel>>, EditSystemUserHandler>();
            services.AddScoped<IRequestHandler<DeleteSystemUserCommand, List<PresentationNotifierModel>>, DeleteSystemUserHandler>();

            services.AddScoped<IRequestHandler<CreateWorkflowInfoCommand, List<PresentationNotifierModel>>, CreateWorkflowInfoHandler>();
            services.AddScoped<IRequestHandler<EditWorkflowInfoCommand, List<PresentationNotifierModel>>, EditWorkflowInfoHandler>();
            services.AddScoped<IRequestHandler<DeleteWorkflowInfoCommand, List<PresentationNotifierModel>>, DeleteWorkflowInfoHandler>();
            services.AddScoped<IRequestHandler<CreateWorkflowCommand, List<PresentationNotifierModel>>, CreateWorkflowHandler>();
            services.AddScoped<IRequestHandler<CloseWorkflowCommand, List<PresentationNotifierModel>>, CloseWorkflowHandler>();

            services.AddScoped<IRequestHandler<CreateWorkflowMessageCategoryCommand, List<PresentationNotifierModel>>, CreateWorkflowMessageCategoryHandler>();
            services.AddScoped<IRequestHandler<EditWorkflowMessageCategoryCommand, List<PresentationNotifierModel>>, EditWorkflowMessageCategoryHandler>();
            services.AddScoped<IRequestHandler<DeleteWorkflowMessageCategoryCommand, List<PresentationNotifierModel>>, DeleteWorkflowMessageCategoryHandler>();

            services.AddScoped<IRequestHandler<CreateWorkflowMessageCommand, List<PresentationNotifierModel>>, CreateWorkflowMessageHandler>();
            services.AddScoped<IRequestHandler<EditWorkflowMessageCommand, List<PresentationNotifierModel>>, EditWorkflowMessageHandler>();
            services.AddScoped<IRequestHandler<DeleteWorkflowMessageCommand, List<PresentationNotifierModel>>, DeleteWorkflowMessageHandler>();
            services.AddScoped<IRequestHandler<SaveReplyCommand, List<PresentationNotifierModel>>, SaveReplyHandler>();

            services.AddScoped<IRequestHandler<CreateWorkflowRecipientCommand, List<PresentationNotifierModel>>, CreateWorkflowRecipientHandler>();
            services.AddScoped<IRequestHandler<EditWorkflowRecipientCommand, List<PresentationNotifierModel>>, EditWorkflowRecipientHandler>();
            services.AddScoped<IRequestHandler<DeleteWorkflowRecipientCommand, List<PresentationNotifierModel>>, DeleteWorkflowRecipientHandler>();
            services.AddScoped<IRequestHandler<UpdateIsReadByMessageRowIdCommand, List<PresentationNotifierModel>>, UpdateIsReadByMessageRowIdHandler>();
            services.AddScoped<IRequestHandler<UpdateIsDeletedByMessageRowIdCommand, List<PresentationNotifierModel>>, UpdateIsDeletedByMessageRowIdHandler>();
            services.AddScoped<IRequestHandler<MoveToFolderCommand, List<PresentationNotifierModel>>, MoveToFolderHandler>();
            services.AddScoped<IRequestHandler<ChangeIsReadCommand, List<PresentationNotifierModel>>, ChangeIsReadHandler>();

            services.AddScoped<IRequestHandler<CreateWorkflowStepDataCommand, List<PresentationNotifierModel>>, CreateWorkflowStepDataHandler>();
            services.AddScoped<IRequestHandler<EditWorkflowStepDataCommand, List<PresentationNotifierModel>>, EditWorkflowStepDataHandler>();
            services.AddScoped<IRequestHandler<DeleteWorkflowStepDataCommand, List<PresentationNotifierModel>>, DeleteWorkflowStepDataHandler>();

            services.AddScoped<IRequestHandler<CreateWorkflowStepCommand, List<PresentationNotifierModel>>, CreateWorkflowStepHandler>();
            services.AddScoped<IRequestHandler<EditWorkflowStepCommand, List<PresentationNotifierModel>>, EditWorkflowStepHandler>();
            services.AddScoped<IRequestHandler<DeleteWorkflowStepCommand, List<PresentationNotifierModel>>, DeleteWorkflowStepHandler>();
            services.AddScoped<IRequestHandler<UpdateWorkflowStepStatusCommand, List<PresentationNotifierModel>>, UpdateWorkflowStepStatusHandler>();
            services.AddScoped<IRequestHandler<CreateWorkflowNextStepCommand, List<PresentationNotifierModel>>, CreateWorkflowNextStepHandler>();

            services.AddScoped<IRequestHandler<CreateWorkflowTempInfoCommand, List<PresentationNotifierModel>>, CreateWorkflowTempInfoHandler>();
            services.AddScoped<IRequestHandler<EditWorkflowTempInfoCommand, List<PresentationNotifierModel>>, EditWorkflowTempInfoHandler>();
            services.AddScoped<IRequestHandler<DeleteWorkflowTempInfoCommand, List<PresentationNotifierModel>>, DeleteWorkflowTempInfoHandler>();

            services.AddScoped<IRequestHandler<CreateWorkflowProcessTemplateCommand, List<PresentationNotifierModel>>, CreateWorkflowProcessTemplateHandler>();
            services.AddScoped<IRequestHandler<EditWorkflowProcessTemplateCommand, List<PresentationNotifierModel>>, EditWorkflowProcessTemplateHandler>();
            services.AddScoped<IRequestHandler<DeleteWorkflowProcessTemplateCommand, List<PresentationNotifierModel>>, DeleteWorkflowProcessTemplateHandler>();


            //Application Layer 
            services.AddScoped<IMessageGroupService, MessageGroupService>();
            services.AddScoped<IMessageRecipientService, MessageRecipientService>();
            services.AddScoped<IMessageRoomService, MessageRoomService>();
            services.AddScoped<IMessageRoomUserService, MessageRoomUserService>();
            services.AddScoped<IMessageService, MessageService>();
            services.AddScoped<IMessageUsersStatusService, MessageUsersStatusService>();

            services.AddScoped<ISchedulerActionService, SchedulerActionService>();
            services.AddScoped<ISchedulerActionPlanService, SchedulerActionPlanService>();
            services.AddScoped<ISchedulerPlanService, SchedulerPlanService>();

            services.AddScoped<ISupportTicketingMessageService, SupportTicketingMessageService>();
            services.AddScoped<ISupportTicketingRoomService, SupportTicketingRoomService>();
            services.AddScoped<ISupportTicketingSupporterAccessService, SupportTicketingSupporterAccessService>();
            services.AddScoped<ISupportTicketingSupporterService, SupportTicketingSupporterService>();
            services.AddScoped<ISupportTicketingTypeService, SupportTicketingTypeService>();

            services.AddScoped<ISystemAttachmentService, SystemAttachmentService>();
            services.AddScoped<ISystemCompanyService, SystemCompanyService>();
            services.AddScoped<ISystemCompanyMailSettingService, SystemCompanyMailSettingService>();
            services.AddScoped<ISystemCompanySmsSettingService, SystemCompanySmsSettingService>();
            services.AddScoped<ISystemCompanySmsTemplateService, SystemCompanySmsTemplateService>();
            services.AddScoped<ISystemDatabaseViewService, SystemDatabaseViewService>();
            services.AddScoped<ISystemEnumService, SystemEnumService>();
            services.AddScoped<ISystemEnumValueService, SystemEnumValueService>();
            services.AddScoped<ISystemMailService, SystemMailService>();
            services.AddScoped<ISystemModelService, SystemModelService>();
            services.AddScoped<ISystemModelPropertyService, SystemModelPropertyService>();
            services.AddScoped<ISystemLanguageService, SystemLanguageService>();
            services.AddScoped<ISystemLoginSliderService, SystemLoginSliderService>();
            services.AddScoped<ISystemHelpService, SystemHelpService>();
            services.AddScoped<ISystemRouteService, SystemRouteService>();
            services.AddScoped<ISystemModuleService, SystemModuleService>();
            services.AddScoped<ISystemSubModuleService, SystemSubModuleService>();
            services.AddScoped<ISystemNavigationMapService, SystemNavigationMapService>();
            services.AddScoped<ISystemNavigationMapTypeService, SystemNavigationMapTypeService>();
            services.AddScoped<ISystemNavigationMapIconGalleryService, SystemNavigationMapIconGalleryService>();

            services.AddScoped<ISystemReportConnectionService, SystemReportConnectionService>(); 
            services.AddScoped<ISystemReportDataParameterService, SystemReportDataParameterService>();
            services.AddScoped<ISystemReportDataParameterSystemicValueService, SystemReportDataParameterSystemicValueService>();
            services.AddScoped<ISystemReportListParameterService, SystemReportListParameterService>();
            services.AddScoped<ISystemReportListParameterDetailService, SystemReportListParameterDetailService>();
            services.AddScoped<ISystemReportParameterService, SystemReportParameterService>();
            services.AddScoped<ISystemReportQueryDataService, SystemReportQueryDataService>();
            services.AddScoped<ISystemReportService, SystemReportService>();

            services.AddScoped<ISystemSearchModelService, SystemSearchModelService>();
            services.AddScoped<ISystemSearchModelPropertyService, SystemSearchModelPropertyService>();
            services.AddScoped<ISystemFunctionService, SystemFunctionService>();
            services.AddScoped<ISystemFunctionModelService, SystemFunctionModelService>();
            services.AddScoped<ISystemSecurityRolePermissionService, SystemSecurityRolePermissionService>();
            services.AddScoped<ISystemSecurityRolePermissionTypeService, SystemSecurityRolePermissionTypeService>();
            services.AddScoped<ISystemSecurityUserPermissionService, SystemSecurityUserPermissionService>();
            services.AddScoped<ISystemSecurityUserPermissionTypeService, SystemSecurityUserPermissionTypeService>();
            services.AddScoped<ISystemTranslateService, SystemTranslateService>();
            services.AddScoped<ISystemRoleService, SystemRoleService>();
            services.AddScoped<ISystemUserService, SystemUserService>();

            services.AddScoped<IWorkflowInfoService, WorkflowInfoService>();
            services.AddScoped<IWorkflowTempInfoService, WorkflowTempInfoService>();
            services.AddScoped<IWorkflowMessageCategoryService, WorkflowMessageCategoryService>();
            services.AddScoped<IWorkflowMessageService, WorkflowMessageService>();
            services.AddScoped<IWorkflowRecipientService, WorkflowRecipientService>();
            services.AddScoped<IWorkflowStepDataService, WorkflowStepDataService>();
            services.AddScoped<IWorkflowStepService, WorkflowStepService>();

            services.AddScoped<IWorkflowProcessTemplateService, WorkflowProcessTemplateService>();

            services.AddScoped<IStoredProcedureService, StoredProcedureService>();

            //Infra.Data Layer
            services.AddScoped<IMessageGroupRepository, MessageGroupRepository>();
            services.AddScoped<IMessageRecipientRepository, MessageRecipientRepository>();
            services.AddScoped<IMessageRepository, MessageRepository>();
            services.AddScoped<IMessageRoomRepository, MessageRoomRepository>();
            services.AddScoped<IMessageRoomUserRepository, MessageRoomUserRepository>();
            services.AddScoped<IMessageUsersStatusRepository, MessageUsersStatusRepository>();

            services.AddScoped<ISchedulerActionPlanRepository, SchedulerActionPlanRepository>();
            services.AddScoped<ISchedulerActionRepository, SchedulerActionRepository>();
            services.AddScoped<ISchedulerPlanRepository, SchedulerPlanRepository>();

            services.AddScoped<ISupportTicketingMessageRepository, SupportTicketingMessageRepository>();
            services.AddScoped<ISupportTicketingRoomRepository, SupportTicketingRoomRepository>();
            services.AddScoped<ISupportTicketingSupporterAccessRepository, SupportTicketingSupporterAccessRepository>();
            services.AddScoped<ISupportTicketingSupporterRepository, SupportTicketingSupporterRepository>();
            services.AddScoped<ISupportTicketingTypeRepository, SupportTicketingTypeRepository>();

            services.AddScoped<ISystemAttachmentRepository, SystemAttachmentRepository>();
            services.AddScoped<ISystemCompanyRepository, SystemCompanyRepository>();
            services.AddScoped<ISystemCompanyMailSettingRepository, SystemCompanyMailSettingRepository>();
            services.AddScoped<ISystemCompanySmsSettingRepository, SystemCompanySmsSettingRepository>();
            services.AddScoped<ISystemCompanySmsTemplateRepository, SystemCompanySmsTemplateRepository>();
            services.AddScoped<ISystemDatabaseViewRepository, SystemDatabaseViewRepository>();
            services.AddScoped<ISystemEnumRepository, SystemEnumRepository>();
            services.AddScoped<ISystemEnumValueRepository, SystemEnumValueRepository>();
            services.AddScoped<ISystemFunctionRepository, SystemFunctionRepository>();
            services.AddScoped<ISystemFunctionModelRepository, SystemFunctionModelRepository>();
            services.AddScoped<ISystemMailRepository, SystemMailRepository>();
            services.AddScoped<ISystemModelRepository, SystemModelRepository>();
            services.AddScoped<ISystemModelPropertyRepository, SystemModelPropertyRepository>();
            services.AddScoped<ISystemLanguageRepository, SystemLanguageRepository>();
            services.AddScoped<ISystemLoginSliderRepository, SystemLoginSliderRepository>();
            services.AddScoped<ISystemHelpRepository, SystemHelpRepository>();
            services.AddScoped<ISystemRouteRepository, SystemRouteRepository>();
            services.AddScoped<ISystemModuleRepository, SystemModuleRepository>();
            services.AddScoped<ISystemSubModuleRepository, SystemSubModuleRepository>();
            services.AddScoped<ISystemNavigationMapRepository, SystemNavigationMapRepository>();
            services.AddScoped<ISystemNavigationMapTypeRepository, SystemNavigationMapTypeRepository>();
            services.AddScoped<ISystemNavigationMapIconGalleryRepository, SystemNavigationMapIconGalleryRepository>();

            services.AddScoped<ISystemReportConnectionRepository, SystemReportConnectionRepository>();
            services.AddScoped<ISystemReportDataParameterRepository, SystemReportDataParameterRepository>();
            services.AddScoped<ISystemReportDataParameterSystemicValueRepository, SystemReportDataParameterSystemicValueRepository>();
            services.AddScoped<ISystemReportListParameterRepository, SystemReportListParameterRepository>();
            services.AddScoped<ISystemReportListParameterDetailRepository, SystemReportListParameterDetailRepository>();
            services.AddScoped<ISystemReportParameterRepository, SystemReportParameterRepository>();
            services.AddScoped<ISystemReportQueryDataRepository, SystemReportQueryDataRepository>();
            services.AddScoped<ISystemReportRepository, SystemReportRepository>();

            services.AddScoped<ISystemSecurityRolePermissionRepository, SystemSecurityRolePermissionRepository>();
            services.AddScoped<ISystemSecurityRolePermissionTypeRepository, SystemSecurityRolePermissionTypeRepository>();
            services.AddScoped<ISystemSecurityUserPermissionRepository, SystemSecurityUserPermissionRepository>();
            services.AddScoped<ISystemSecurityUserPermissionTypeRepository, SystemSecurityUserPermissionTypeRepository>();
            services.AddScoped<ISystemSearchModelRepository, SystemSearchModelRepository>();
            services.AddScoped<ISystemSearchModelPropertyRepository, SystemSearchModelPropertyRepository>();
            services.AddScoped<ISystemTranslateRepository, SystemTranslateRepository>();
            services.AddScoped<ISystemRoleRepository, SystemRoleRepository>();
            services.AddScoped<ISystemUserRepository, SystemUserRepository>();

            services.AddScoped<IWorkflowInfoRepository, WorkflowInfoRepository>();
            services.AddScoped<IWorkflowTempInfoRepository, WorkflowTempInfoRepository>();
            services.AddScoped<IWorkflowMessageCategoryRepository, WorkflowMessageCategoryRepoistory>();
            services.AddScoped<IWorkflowMessageRepository, WorkflowMessageRepository>();
            services.AddScoped<IWorkflowRecipientRepository, WorkflowRecipientRepository>();
            services.AddScoped<IWorkflowStepDataRepository, WorkflowStepDataRepository>();
            services.AddScoped<IWorkflowStepRepository, WorkflowStepRepository>();

            services.AddScoped<IWorkflowProcessTemplateRepository, WorkflowProcessTemplateRepository>();

            services.AddScoped<IDatabaseViewsRepository, DatabaseViewsRepository>();

            services.AddScoped<IStoredProcedureRepository, StoredProcedureRepository>();

            services.AddScoped<ISecurityPermissionFunctions, SecurityPermissionFunctions>();
            services.AddScoped<ISecurityPermissionFunctionService, SecurityPermissionFunctionService>();
        }
    }

}
