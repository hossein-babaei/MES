using AutoMapper;
using MES.Application.Library.Enums;
using MES.Application.Library.Models;
using MES.Application.ViewModels.Message;
using MES.Application.ViewModels.Scheduler;
using MES.Application.ViewModels.StoredProcedure;
using MES.Application.ViewModels.SupportTicketing;
using MES.Application.ViewModels.System;
using MES.Application.ViewModels.Workflow;
using MES.Application.ViewModels.WorkflowProcess;
using MES.Domain.Models;
using MES.Domain.Models.Message;
using MES.Domain.Models.Scheduler;
using MES.Domain.Models.StoredProcedure;
using MES.Domain.Models.System;
using MES.Domain.Models.Workflow;
using MES.Domain.Models.WorkflowProcess;
using System.Linq;

namespace MES.Application.AutoMapper
{
    public class DomainToViewModelProfile : Profile
    {
        public DomainToViewModelProfile()
        {
            CreateMap<MessageGroup, MessageGroupViewModel>();
            CreateMap<MessageGroup, GetEditMessageGroupViewModel>()
                .ForMember(dto => dto.RoomUsers, conf => conf.MapFrom(item => item.MessageRoom.MessageRoomUsers_MessageRoomId));

            CreateMap<MessageRecipient, MessageRecipientViewModel>();
            CreateMap<MessageRecipient, ChatConversationsMessageReceiversJsonViewModel>();

            CreateMap<MessageRoom, MessageRoomViewModel>();

            CreateMap<MessageRoomUser, MessageRoomUserViewModel>();
            CreateMap<MessageRoomUser, MessageRoomUserWithUserInfo>()
                .ForMember(dto => dto.Firstname, conf => conf.MapFrom(item => item.ApplicationUser.Firstname))
                .ForMember(dto => dto.Lastname, conf => conf.MapFrom(item => item.ApplicationUser.Lastname));

            CreateMap<Message, MessageViewModel>();
            CreateMap<Message, MessageWithSenderViewModel>()
                .ForMember(dto => dto.SenderFirstname, conf => conf.MapFrom(item => item.ApplicationUser.Firstname))
                .ForMember(dto => dto.SenderLastname, conf => conf.MapFrom(item => item.ApplicationUser.Lastname));

            CreateMap<Message, ChatConversationsViewModel>()
                .ForMember(dto => dto.IsRead, conf => conf.MapFrom(item => item.MessageRecipients_MessageId.All(a => a.IsRead)))
                .ForMember(dto => dto.Receivers, conf => conf.MapFrom(item => item.MessageRecipients_MessageId))
                .ForMember(dto => dto.SenderFirstname, conf => conf.MapFrom(item => item.ApplicationUser.Firstname))
                .ForMember(dto => dto.SenderLastname, conf => conf.MapFrom(item => item.ApplicationUser.Lastname))
                .ForMember(dto => dto.ReplyMessage, conf => conf.MapFrom(item => item.ReplyMessage));

            CreateMap<MessageUsersStatus, MessageUsersStatusViewModel>();

            CreateMap<SchedulerAction, SchedulerActionViewModel>();
            CreateMap<SchedulerAction, SchedulerActionFilterViewModel>();

            CreateMap<SchedulerActionPlan, SchedulerActionPlanViewModel>();
            CreateMap<SchedulerActionPlan, RelatedActionViewModel>()
                .ForMember(dto => dto.Name, conf => conf.MapFrom(item => item.SchedulerAction.ActionName))
                .ForMember(dto => dto.Status, conf => conf.MapFrom(item => item.SchedulerAction.IsActive ? "Active" : "Deactive"))
                .ForMember(dto => dto.Status, conf => conf.MapFrom(item => item.SchedulerAction.ActionType.Equals(SchedulerActionTypes.ApiCall) ? "Api Call" : "Execute Query"));

            CreateMap<SchedulerPlan, SchedulerPlanViewModel>();
            CreateMap<SchedulerPlan, SchedulerPlanFilterViewModel>();
            CreateMap<SchedulerPlan, SchedulerPlanManagementViewModel>();

            CreateMap<SupportTicketingMessage, SupportTicketingMessageViewModel>();
            CreateMap<SupportTicketingMessage, SupportTicketingDetailMessageViewModel>()
                .ForMember(dto => dto.SenderName, conf => conf.MapFrom(item => item.ApplicationUser.Firstname + " " + item.ApplicationUser.Lastname));

            CreateMap<SupportTicketingRoom, SupportTicketingRoomViewModel>();
            CreateMap<SupportTicketingRoom, TicketListDialogViewModel>();

            CreateMap<SupportTicketingSupporterAccess, SupportTicketingSupporterAccessViewModel>();

            CreateMap<SupportTicketingSupporter, SupportTicketingSupporterViewModel>();
            CreateMap<SupportTicketingSupporter, EditSupporterViewModel>()
                .ForMember(dto => dto.FullName, conf => conf.MapFrom(item => item.ApplicationUser.Firstname + " " + item.ApplicationUser.Lastname));

            CreateMap<SupportTicketingType, SupportTicketingTypeViewModel>();

            CreateMap<SystemAttachment, SystemAttachmentViewModel>();

            CreateMap<SystemCompany, SystemCompanyViewModel>();

            CreateMap<SystemCompanyMailSetting, SystemCompanyMailSettingViewModel>();

            CreateMap<SystemCompanySmsSetting, SystemCompanySmsSettingViewModel>();
            CreateMap<SystemCompanySmsSetting, SystemCompanySmsCredentialsViewModel>();

            CreateMap<SystemCompanySmsTemplate, SystemCompanySmsTemplateViewModel>();

            CreateMap<SystemColumn, SystemColumnViewModel>();

            CreateMap<SystemDatabaseView, SystemDatabaseViewViewModel>();

            CreateMap<SystemEnum, SystemEnumViewModel>();
            CreateMap<SystemEnum, EnumWithValueCollectionModel>()
                .ForMember(dto => dto.EnumValues, conf => conf.MapFrom(item => item.SystemEnumValues_EnumId));

            CreateMap<SystemEnumValue, SystemEnumValueViewModel>();
            CreateMap<SystemEnumValue, SystemEnumValueModel>();

            CreateMap<SystemHelp, SystemHelpViewModel>();
            CreateMap<SystemHelp, SystemHelpWithUserViewModel>()
                .ForMember(dto => dto.UserFullname, conf => conf.MapFrom(a => a.ApplicationUser.Firstname + " " + a.ApplicationUser.Lastname));
            CreateMap<SystemHelp, TemplateSystemHelpVM>();

            CreateMap<SystemLanguage, SystemLanguageViewModel>();
            CreateMap<SystemLanguage, ChangeLanguageDropDownViewModel>();

            CreateMap<SystemLoginSlider, SystemLoginSliderViewModel>();

            CreateMap<SystemMail, SystemMailViewModel>();

            CreateMap<SystemFunction, SystemFunctionViewModel>();
            CreateMap<SystemFunction, FunctionIdTitlePairViewModel>()
                .ForMember(dto => dto.Title, conf => conf.MapFrom(a => string.IsNullOrWhiteSpace(a.Code) ? a.Name : a.Name + " | " + a.Code));
            CreateMap<SystemFunction, SystemFunctionWithNavigationPropertiesViewModel>()
                .ForMember(dto => dto.SubModule, conf => conf.MapFrom(a => a.SystemSubModule))
                .ForMember(dto => dto.FunctionModels, conf => conf.MapFrom(a => a.SystemFunctionModels_SystemFunctionId));

            CreateMap<SystemFunctionModel, SystemFunctionModelViewModel>();
            CreateMap<SystemFunctionModel, SystemFunctionModelWithNavigationPropertiesViewModel>()
                .ForMember(dto => dto.SystemModel, conf => conf.MapFrom(a => a.SystemModel))
                .ForMember(dto => dto.SystemFunction, conf => conf.MapFrom(a => a.SystemFunction));
            CreateMap<SystemFunctionModel, SystemFunctionModelWithModelViewModel>()
                .ForMember(dto => dto.FunctionId, conf => conf.MapFrom(a => a.SystemFunctionId))
                .ForMember(dto => dto.ModelId, conf => conf.MapFrom(a => a.SystemModelId))
                .ForMember(dto => dto.ModelName, conf => conf.MapFrom(a => a.SystemModel.Name))
                .ForMember(dto => dto.Properties, conf => conf.MapFrom(a => a.SystemModel.Properties_SystemModelId));

            CreateMap<SystemModule, SystemModuleViewModel>();

            CreateMap<SystemSubModule, SystemSubModuleViewModel>();

            CreateMap<ApplicationRole, SystemRoleViewModel>();

            CreateMap<ApplicationUser, SystemUserViewModel>();
            CreateMap<ApplicationUser, UserProfileModel>();
            CreateMap<ApplicationUser, EditUserViewModel>()
                .ForMember(dto => dto.ValidFromDateString, conf => conf.MapFrom(item => item.ValidFrom.ToString("yyyy/MM/dd")))
                .ForMember(dto => dto.ValidToDateString, conf => conf.MapFrom(item => item.ValidTo.HasValue ? item.ValidTo.Value.ToString("yyyy/MM/dd") : null));

            CreateMap<SystemModel, SystemModelViewModel>();
            CreateMap<SystemModel, SystemModelWithPropetiesForCacheModel>()
                .ForMember(dto => dto.Properties, conf => conf.MapFrom(item => item.Properties_SystemModelId));

            CreateMap<SystemModel, SystemModelWithNavigationPropertiesViewModel>()
                .ForMember(dto => dto.SystemModelProperties, conf => conf.MapFrom(a => a.Properties_SystemModelId))
                .ForMember(dto => dto.SystemFunctionModels, conf => conf.MapFrom(a => a.SystemFunctionModels_SystemModelId));

            CreateMap<SystemModelProperty, SystemModelPropertyViewModel>();
            CreateMap<SystemModelProperty, SystemModelPropertyForCacheModel>();

            CreateMap<SystemModelSearchDefault, SystemModelSearchDefaultViewModel>();

            CreateMap<SystemModule, SystemModuleViewModel>();

            CreateMap<SystemNavigationMap, SystemNavigationMapViewModel>();
            CreateMap<SystemNavigationMap, SidebarNavigationMapViewModel>();
            CreateMap<SystemNavigationMap, NavigationMapPartialViewModel>();
            CreateMap<SystemNavigationMap, SystemNavigationMapJsonViewModel>();

            CreateMap<SystemNavigationMapIconGallery, SystemNavigationMapIconGalleryViewModel>();

            CreateMap<SystemNavigationMapType, SystemNavigationMapTypeViewModel>();

            CreateMap<SystemReportConnection, SystemReportConnectionViewModel>();

            CreateMap<SystemReportDataParameter, SystemReportDataParameterViewModel>();
            CreateMap<SystemReportDataParameter, SystemReportDataParameterDetailViewModel>()
                .ForMember(dto => dto.SystemReportParameterTitle, conf => conf.MapFrom(a => a.SystemReportParameter.Title))
                .ForMember(dto => dto.SystemReportParameterType, conf => conf.MapFrom(a => a.SystemReportParameter.ParameterType))
                .ForMember(dto => dto.SystemReportParameterTypeTitle, conf => conf.MapFrom(a => a.SystemReportParameter.ParameterType.ToString()));
            CreateMap<SystemReportDataParameter, SystemReportDataParameterItemViewerViewModel>()
                .ForMember(dto => dto.SystemReportParameter, conf => conf.MapFrom(a => a.SystemReportParameter))
                .ForMember(dto => dto.SystemicValue, conf => conf.MapFrom(a => a.SystemicValueId.HasValue ? a.SystemicValue : new SystemReportDataParameterSystemicValue()));

            CreateMap<SystemReportDataParameterSystemicValue, SystemReportDataParameterSystemicValueViewModel>();

            CreateMap<SystemReportListParameter, SystemReportListParameterViewModel>();
            CreateMap<SystemReportListParameter, SystemReportListParameterItemViewerViewModel>()
                .ForMember(dto => dto.SystemReportListParameters, conf => conf.MapFrom(a => a.SystemReportListParameterDetails_ReportListParameterId));

            CreateMap<SystemReportListParameterDetail, SystemReportListParameterDetailViewModel>();

            CreateMap<SystemReportParameter, SystemReportParameterViewModel>();
            CreateMap<SystemReportParameter, SystemReportParameterItemViewerViewModel>()
                .ForMember(dto => dto.SystemReportListParameter, conf => conf.MapFrom(a => a.SystemReportListParameter));

            CreateMap<SystemReportQueryData, SystemReportQueryDataViewModel>();

            CreateMap<SystemReport, SystemReportViewModel>();
            CreateMap<SystemReport, SystemReportManagementViewModel>()
                .ForMember(dto => dto.ReportConnectionTitle, conf => conf.MapFrom(a => a.SystemReportConnection.Title));
            CreateMap<SystemReport, SystemReportItemViewerViewModel>()
                //.ForMember(dto => dto.Title, conf => conf.MapFrom(a => a.Title))
                .ForMember(dto => dto.SystemReportConnection, conf => conf.MapFrom(a => a.SystemReportConnection))
                .ForMember(dto => dto.SystemReportQueryData, conf => conf.MapFrom(a => a.SystemReportQueryData))
                .ForMember(dto => dto.SystemReportDataParameters, conf => conf.MapFrom(a => a.SystemReportDataParameters_SystemReportId));

            CreateMap<SystemReport, EditSystemReportViewModel>()
                .ForMember(dto => dto.SystemReportQueryDataTitle, conf => conf.MapFrom(a => a.SystemReportQueryDataId.HasValue ? a.SystemReportQueryData.Title : ""))
                .ForMember(dto => dto.SystemReportConnectionTitle, conf => conf.MapFrom(a => a.SystemReportConnection.Title));

            CreateMap<SystemSecurityRolePermission, SystemSecurityRolePermissionViewModel>();

            CreateMap<SystemSecurityRolePermissionType, SystemSecurityRolePermissionTypeViewModel>();

            CreateMap<SystemRoute, SystemRouteViewModel>();
            CreateMap<SystemRoute, FunctionRouteByTypeViewModel>()
                .ForMember(dto => dto.Url, conf => conf.MapFrom(a => $"/{a.ControllerName}/{a.ActionName}{a.QueryString}"));
            CreateMap<SystemRoute, SystemRouteWithFunctionViewModel>()
                .ForMember(dto => dto.FunctionName, conf => conf.MapFrom(item => item.SystemFunction.Name));
            CreateMap<SystemRoute, SystemRouteManagementViewModel>()
                .ForMember(dto => dto.RelatedFunctionTitle, conf => conf.MapFrom(item => item.FunctionId.HasValue ? $"{item.SystemFunction.Name} - {item.SystemFunction.Code}" : "---"))
                .ForMember(dto => dto.QueryString, conf => conf.MapFrom(item => string.IsNullOrWhiteSpace(item.QueryString) ? "---" : item.QueryString));


            CreateMap<SystemSearchModel, SystemSearchModelViewModel>();
            CreateMap<SystemSearchModel, SystemSearchModelsCacheModel>()
                .ForMember(dto => dto.Properties, conf => conf.MapFrom(item => item.Properties_SystemSearchModelId));

            CreateMap<SystemSearchModelProperty, SystemSearchModelPropertyViewModel>();
            CreateMap<SystemSearchModelProperty, SystemSearchModelPropertyCacheModel>();

            CreateMap<SystemSecurityUserPermission, SystemSecurityUserPermissionViewModel>();
            CreateMap<SystemSecurityUserPermission, SystemSecurityUserPermissionForBuildSecurityTreeViewModel>()
                .ForMember(dto => dto.Types, conf => conf.MapFrom(item => item.Types_UserPermissionId.Select(a => a.Type)));

            CreateMap<SystemSecurityUserPermissionType, SystemSecurityUserPermissionTypeViewModel>();

            CreateMap<SystemSubModule, SystemSubModuleViewModel>();

            CreateMap<SystemTranslate, SystemTranslateViewModel>();
            CreateMap<SystemTranslate, MassTranslationViewModel>();
            CreateMap<SystemTranslate, SystemTranslateManagementViewModel>()
                .ForMember(dto => dto.LanguageName, conf => conf.MapFrom(item => item.SystemLanguage.Name))
                .ForMember(dto => dto.RegionShortName, conf => conf.MapFrom(item => item.SystemLanguage.RegionShortName));
            CreateMap<SystemTranslate, TemplateSystemTranslateViewModel>()
                .ForMember(dto => dto.LanguageName, conf => conf.MapFrom(item => item.SystemLanguage.Name))
                .ForMember(dto => dto.RegionShortName, conf => conf.MapFrom(item => item.SystemLanguage.RegionShortName))
                .ForMember(dto => dto.RowState, conf => conf.MapFrom (item => Library.Enums.ChangeTrackerState.None));
            CreateMap<SystemTranslate, ClientSideTranslatesVM>()
                .ForMember(dto => dto.Value, conf => conf.MapFrom(item => string.IsNullOrWhiteSpace(item.Value) ? item.Key : item.Value))
                .ForMember(dto => dto.LanguageName, conf => conf.MapFrom(item => item.SystemLanguage.Name));

            CreateMap<WorkflowInfo, WorkflowInfoViewModel>();

            CreateMap<WorkflowMessage, WorkflowMessageViewModel>();

            CreateMap<WorkflowMessageCategory, WorkflowMessageCategoryViewModel>();

            CreateMap<WorkflowRecipient, WorkflowRecipientViewModel>();

            CreateMap<WorkflowStep, WorkflowStepViewModel>();

            CreateMap<WorkflowStepData, WorkflowStepDataViewModel>();

            CreateMap<WorkflowTempInfo, WorkflowTempInfoViewModel>();

            CreateMap<WorkflowProcessTemplate, WorkflowProcessTemplateViewModel>();

            CreateMap<StoredProcedureMaster, StoredProcedureMasterViewModel>();
            CreateMap<StoredProcedureDetail, StoredProcedureDetailViewModel>();
        }
    }
}
