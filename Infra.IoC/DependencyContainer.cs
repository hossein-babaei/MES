using MediatR;
using MES.Application.Interfaces.System;
using MES.Application.Interfaces.Workflow;
using MES.Application.Library.Localizer;
using MES.Application.Library.PresentationNotifier;
using MES.Application.Services.System;
using MES.Application.Services.Workflow;
using MES.Domain.Base.Interfaces;
using MES.Domain.CommandHandlers.System.SystemHelp;
using MES.Domain.CommandHandlers.System.SystemLanguage;
using MES.Domain.CommandHandlers.System.SystemTranslate;
using MES.Domain.CommandHandlers.Workflow.WorkflowInfo;
using MES.Domain.CommandHandlers.Workflow.WorkflowMessageCategory;
using MES.Domain.Commands.System.SystemHelp;
using MES.Domain.Commands.System.SystemLanguage;
using MES.Domain.Commands.System.SystemTranslate;
using MES.Domain.Commands.Workflow.WorkflowInfo;
using MES.Domain.Commands.Workflow.WorkflowMessageCategory;
using MES.Domain.Core.Bus;
using MES.Domain.Interfaces.System;
using MES.Domain.Interfaces.Workflow;
using MES.Infra.Bus;
using MES.Infra.Data.Base;
using MES.Infra.Data.Context;
using MES.Infra.Data.Repository.System;
using MES.Infra.Data.Repository.Workflow;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;

namespace MES.IoC
{

    public class DependencyContainer
    {
        public static void RegisterServices(IServiceCollection services)
        {
            services.AddScoped<Func<ApplicationDbContext>>((provider) => () => provider.GetService<ApplicationDbContext>());
            services.AddScoped<DbFactory>();
            services.AddScoped<IUnitOfWork, UnitOfWork>();

            services.AddScoped<ILocalizer, Localizer>();
            services.AddSingleton<IPresentationNotifier, PresentationNotifier>();

            //Domain InMemoryBus MediatR
            services.AddScoped<IMediatorHandler, InMemoryBus>();

            //Domain Handlers
            services.AddScoped<IRequestHandler<CreateSystemTranslateCommand , List<PresentationNotifierModel>>, CreateSystemTranslateHandler>();
            services.AddScoped<IRequestHandler<EditSystemTranslateCommand, List<PresentationNotifierModel>>, EditSystemTranslateHandler>();
            services.AddScoped<IRequestHandler<DeleteSystemTranslateCommand, List<PresentationNotifierModel>>, DeleteSystemTranslateHandler>();

            services.AddScoped<IRequestHandler<CreateSystemLanguageCommand, List<PresentationNotifierModel>>, CreateSystemLanguageHandler>();
            services.AddScoped<IRequestHandler<EditSystemLanguageCommand, List<PresentationNotifierModel>>, EditSystemLanguageHandler>();
            services.AddScoped<IRequestHandler<DeleteSystemTranslateCommand, List<PresentationNotifierModel>>, DeleteSystemTranslateHandler>();

            services.AddScoped<IRequestHandler<CreateSystemHelpCommand, List<PresentationNotifierModel>>, CreateSystemHelpHandler>();
            services.AddScoped<IRequestHandler<EditSystemHelpCommand, List<PresentationNotifierModel>>, EditSystemHelpHandler>();
            services.AddScoped<IRequestHandler<DeleteSystemHelpCommand, List<PresentationNotifierModel>>, DeleteSystemHelpHandler>();

            services.AddScoped<IRequestHandler<CreateWorkflowInfoCommand, List<PresentationNotifierModel>>, CreateWorkflowInfoHandler>();
            services.AddScoped<IRequestHandler<EditWorkflowInfoCommand, List<PresentationNotifierModel>>, EditWorkflowInfoHandler>();
            services.AddScoped<IRequestHandler<DeleteWorkflowInfoCommand, List<PresentationNotifierModel>>, DeleteWorkflowInfoHandler>();

            services.AddScoped<IRequestHandler<CreateWorkflowMessageCategoryCommand, List<PresentationNotifierModel>>, CreateWorkflowMessageCategoryHandler>();
            services.AddScoped<IRequestHandler<EditWorkflowMessageCategoryCommand, List<PresentationNotifierModel>>, EditWorkflowMessageCategoryHandler>();
            services.AddScoped<IRequestHandler<DeleteWorkflowMessageCategoryCommand, List<PresentationNotifierModel>>, DeleteWorkflowMessageCategoryHandler>();


            //Application Layer 
            services.AddScoped<ISystemLanguageService, SystemLanguageService>();
            services.AddScoped<ISystemHelpService, SystemHelpService>();
            services.AddScoped<ISystemTranslateService, SystemTranslateService>();
            services.AddScoped<IWorkflowInfoService, WorkflowInfoService>();
            services.AddScoped<IWorkflowMessageCategoryService, WorkflowMessageCategoryService>();
            services.AddScoped<IWorkflowMessageService, WorkflowMessageService>();
            services.AddScoped<IWorkflowRecipientService, WorkflowRecipientService>();
            services.AddScoped<IWorkflowStepDataService, WorkflowStepDataService>();
            services.AddScoped<IWorkflowStepService, WorkflowStepService>();

            //Infra.Data Layer
            services.AddScoped<ISystemLanguageRepository, SystemLanguageRepository>();
            services.AddScoped<ISystemHelpRepository, SystemHelpRepository>();
            services.AddScoped<ISystemTranslateRepository, SystemTranslateRepository>();
            services.AddScoped<IWorkflowInfoRepository, WorkflowInfoRepository>();
            services.AddScoped<IWorkflowMessageCategoryRepository, WorkflowMessageCategoryRepoistory>();
            services.AddScoped<IWorkflowMessageRepository, WorkflowMessageRepository>();
            services.AddScoped<IWorkflowRecipientRepository, WorkflowRecipientRepository>();
            services.AddScoped<IWorkflowStepDataRepository, WorkflowStepDataRepository>();
            services.AddScoped<IWorkflowStepRepository, WorkflowStepRepository>();
        }
    }

}
