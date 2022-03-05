using MediatR;
using MES.Application.Interfaces;
using MES.Application.Interfaces.Message;
using MES.Application.Interfaces.System;
using MES.Application.Interfaces.Workflow;
using MES.Application.Library.Localizer;
using MES.Application.Library.PresentationNotifier;
using MES.Application.Services;
using MES.Application.Services.Message;
using MES.Application.Services.System;
using MES.Application.Services.Workflow;
using MES.Application.Web.Interfaces;
using MES.Application.Web.Services;
using MES.Domain.Base.Interfaces;
using MES.Domain.CommandHandlers.Message.MessageRecipient;
using MES.Domain.CommandHandlers.System.SystemAttachment;
using MES.Domain.CommandHandlers.System.SystemCompany;
using MES.Domain.CommandHandlers.System.SystemCompanyMailSetting;
using MES.Domain.CommandHandlers.System.SystemCompanySmsSetting;
using MES.Domain.CommandHandlers.System.SystemCompanySmsTemplate;
using MES.Domain.CommandHandlers.System.SystemDatabaseView;
using MES.Domain.CommandHandlers.System.SystemEnum;
using MES.Domain.CommandHandlers.System.SystemEnumValue;
using MES.Domain.CommandHandlers.System.SystemFunction;
using MES.Domain.CommandHandlers.System.SystemHelp;
using MES.Domain.CommandHandlers.System.SystemLanguage;
using MES.Domain.CommandHandlers.System.SystemLoginSlider;
using MES.Domain.CommandHandlers.System.SystemMail;
using MES.Domain.CommandHandlers.System.SystemModel;
using MES.Domain.CommandHandlers.System.SystemModelProperty;
using MES.Domain.CommandHandlers.System.SystemModule;
using MES.Domain.CommandHandlers.System.SystemNavigationMap;
using MES.Domain.CommandHandlers.System.SystemNavigationMapType;
using MES.Domain.CommandHandlers.System.SystemRole;
using MES.Domain.CommandHandlers.System.SystemRoute;
using MES.Domain.CommandHandlers.System.SystemSearchModel;
using MES.Domain.CommandHandlers.System.SystemSearchModelProperty;
using MES.Domain.CommandHandlers.System.SystemSecurityUserPermission;
using MES.Domain.CommandHandlers.System.SystemSecurityUserPermission.Custom;
using MES.Domain.CommandHandlers.System.SystemSecurityUserPermissionType;
using MES.Domain.CommandHandlers.System.SystemSecurityUserPermissionType.Custom;
using MES.Domain.CommandHandlers.System.SystemSubModule;
using MES.Domain.CommandHandlers.System.SystemTranslate;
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
using MES.Domain.Commands.Message.MessageRecipient;
using MES.Domain.Commands.System.SystemAttachment;
using MES.Domain.Commands.System.SystemCompany;
using MES.Domain.Commands.System.SystemCompanyMailSetting;
using MES.Domain.Commands.System.SystemCompanySmsSetting;
using MES.Domain.Commands.System.SystemCompanySmsTemplate;
using MES.Domain.Commands.System.SystemDatabaseView;
using MES.Domain.Commands.System.SystemEnum;
using MES.Domain.Commands.System.SystemEnumValue;
using MES.Domain.Commands.System.SystemFunction;
using MES.Domain.Commands.System.SystemHelp;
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
using MES.Domain.Commands.System.SystemSecurityUserPermission.Custom;
using MES.Domain.Commands.System.SystemSecurityUserPermissionType;
using MES.Domain.Commands.System.SystemSecurityUserPermissionType.Custom;
using MES.Domain.Commands.System.SystemSubModule;
using MES.Domain.Commands.System.SystemTranslate;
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
using MES.Domain.Core.Bus;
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
            services.AddSingleton<IPresentationNotifier, PresentationNotifier>();

            services.AddScoped<IAdvancedSearch, AdvancedSearch>();
            services.AddScoped<IAdvancedSearchService, AdvancedSearchService>();

            //Domain InMemoryBus MediatR
            services.AddScoped<IMediatorHandler, InMemoryBus>();

            //Domain Handlers
            services.AddScoped<IRequestHandler<CreateMessageRecipientCommand, List<PresentationNotifierModel>>, CreateMessageRecipientHandler>();
            services.AddScoped<IRequestHandler<EditMessageRecipientCommand, List<PresentationNotifierModel>>, EditMessageRecipientHandler>();
            services.AddScoped<IRequestHandler<DeleteMessageRecipientCommand, List<PresentationNotifierModel>>, DeleteMessageRecipientHandler>();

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

            services.AddScoped<IRequestHandler<CreateSystemNavigationMapTypeCommand, List<PresentationNotifierModel>>, CreateSystemNavigationMapTypeHandler>();
            services.AddScoped<IRequestHandler<EditSystemNavigationMapTypeCommand, List<PresentationNotifierModel>>, EditSystemNavigationMapTypeHandler>();
            services.AddScoped<IRequestHandler<DeleteSystemNavigationMapTypeCommand, List<PresentationNotifierModel>>, DeleteSystemNavigationMapTypeHandler>();

            services.AddScoped<IRequestHandler<CreateSystemSecurityUserPermissionCommand, List<PresentationNotifierModel>>, CreateSystemSecurityUserPermissionHandler>();
            services.AddScoped<IRequestHandler<EditSystemSecurityUserPermissionCommand, List<PresentationNotifierModel>>, EditSystemSecurityUserPermissionHandler>();
            services.AddScoped<IRequestHandler<DeleteSystemSecurityUserPermissionCommand, List<PresentationNotifierModel>>, DeleteSystemSecurityUserPermissionHandler>();
            services.AddScoped<IRequestHandler<CreateSecurityUserPermissionDefaultsForUserCommand, List<PresentationNotifierModel>>, CreateSecurityUserPermissionDefaultsForUserHandler>();

            services.AddScoped<IRequestHandler<CreateSystemSecurityUserPermissionTypeCommand, List<PresentationNotifierModel>>, CreateSystemSecurityUserPermissionTypeHandler>();
            services.AddScoped<IRequestHandler<EditSystemSecurityUserPermissionTypeCommand, List<PresentationNotifierModel>>, EditSystemSecurityUserPermissionTypeHandler>();
            services.AddScoped<IRequestHandler<DeleteSystemSecurityUserPermissionTypeCommand, List<PresentationNotifierModel>>, DeleteSystemSecurityUserPermissionTypeHandler>();
            services.AddScoped<IRequestHandler<DeleteUserPermissionTypeByPermissionIdListCommand, List<PresentationNotifierModel>>, DeleteUserPermissionTypeByPermissionIdListHandler>();
            services.AddScoped<IRequestHandler<EditUserPermissionsCommand, List<PresentationNotifierModel>>, EditUserPermissionsHandler>();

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


            //Application Layer 
            services.AddScoped<IMessageRecipientService, MessageRecipientService>();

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
            services.AddScoped<ISystemSearchModelService, SystemSearchModelService>();
            services.AddScoped<ISystemSearchModelPropertyService, SystemSearchModelPropertyService>();
            services.AddScoped<ISystemFunctionService, SystemFunctionService>();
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

            //Other Helpers
            services.AddScoped<IReadTranslates, ReadTranslates>();
            services.AddScoped<IMemoryCacheEntryUpdater, MemoryCacheEntryUpdater>();
        }
    }

}
