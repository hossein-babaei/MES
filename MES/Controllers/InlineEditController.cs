using MES.Application.Interfaces.Message;
using MES.Application.Interfaces.Scheduler;
using MES.Application.Interfaces.SupportTicketing;
using MES.Application.Interfaces.System;
using MES.Application.Library.Attributes;
using MES.Application.Library.Enums;
using MES.Application.Library.Extenstions;
using MES.Application.ViewModels.Template;
using MES.Domain.Base.Interfaces;
using MES.Hubs;
using MES.Mvc.Helpers;
using MES.Mvc.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.SignalR;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Localization;
using System;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Threading.Tasks;

namespace MES.Mvc.Controllers
{
    [Authorize("Authorization")]
    [Module("Administration")]
    [SubModule("System", "SYS")]
    public class InlineEditController : BaseController
    {
        private readonly IMemoryCache _memoryCache;
        private readonly ISystemUserService _userService;
        private readonly ISystemTranslateService _systemTranslateService;
        private readonly IMessageGroupService _messageGroupService;
        private readonly ISystemNavigationMapTypeService _systemNavigationMapTypeService;
        private readonly ISchedulerActionService _schedulerActionService;
        private readonly ISchedulerPlanService _schedulerPlanService;
        private readonly ISystemModelService _systemModelService;
        private readonly ISystemModelPropertyService _systemModelPropertyService;
        private readonly ISupportTicketingSupporterService _supportTicketingSupporterService;
        private readonly ISupportTicketingTypeService _supportTicketingTypeService;
        private readonly ISystemRouteService _systemRouteService;
        private readonly ISystemReportConnectionService _systemReportConnection;
        private readonly ISystemReportQueryDataService _systemReportQueryDataService;
        private readonly ISystemReportListParameterService _systemReportListParameter;
        private readonly ISystemReportListParameterDetailService _systemReportListParameterDetailService;
        private readonly ISystemReportParameterService _systemReportParameterService;

        public InlineEditController(IUnitOfWork unitOfWork, IHubContext<SystemHub> systemHub, IStringLocalizer<MessageResource> localizer, IMemoryCache memoryCache, ISystemUserService userService, ISystemTranslateService systemTranslateService, IMessageGroupService messageGroupService, ISystemNavigationMapTypeService systemNavigationMapTypeService, ISchedulerActionService schedulerActionService, ISchedulerPlanService schedulerPlanService, ISystemModelService systemModelService, ISystemModelPropertyService systemModelPropertyService, ISupportTicketingSupporterService supportTicketingSupporterService, ISupportTicketingTypeService supportTicketingTypeService, ISystemRouteService systemRouteService, ISystemReportConnectionService systemReportConnection, ISystemReportQueryDataService systemReportQueryDataService, ISystemReportListParameterDetailService systemReportListParameterDetailService, ISystemReportParameterService systemReportParameterService)
        : base(unitOfWork, systemHub, localizer)
        {
            _memoryCache = memoryCache;
            _userService = userService;
            _systemTranslateService = systemTranslateService;
            _messageGroupService = messageGroupService;
            _systemNavigationMapTypeService = systemNavigationMapTypeService;
            _schedulerActionService = schedulerActionService;
            _schedulerPlanService = schedulerPlanService;
            _systemModelService = systemModelService;
            _systemModelPropertyService = systemModelPropertyService;
            _supportTicketingSupporterService = supportTicketingSupporterService;
            _supportTicketingTypeService = supportTicketingTypeService;
            _systemRouteService = systemRouteService;
            _systemReportConnection = systemReportConnection;
            _systemReportQueryDataService = systemReportQueryDataService;
            _systemReportListParameterDetailService = systemReportListParameterDetailService;
            _systemReportParameterService = systemReportParameterService;
        }

        [HttpPost]
        [ActionType(SystemRouteTypes.Other)]
        [Display(Name = "Save Inline Edit User")]
        [ActionFunction("System User Management", "InlineEditVM")]
        public async Task<IActionResult> EditSystemUserListViewModel(InlineEditVM input)
        {
            if (string.IsNullOrEmpty(input.CacheId))
            {
                var item = await _userService.Find(input.RowId);
                if (item == null)
                    return NotFound();

                if (input.Column == "Firstname")
                    item.Firstname = input.Value;
                else if (input.Column == "Lastname")
                    item.Lastname = input.Value;
                else if (input.Column == "Email")
                    item.Email = input.Value;
                else if (input.Column == "PhoneNumber")
                    item.PhoneNumber = input.Value;

                try
                {
                    await _userService.Update(item);
                    await SaveChanges();
                }
                catch (Exception e)
                {
                    return StatusCode(500, e.Message);
                }
            }
            //else
            //{
            //    var cachedData = _memoryCache.Get<List<ApplicationUser>>(input.CacheId);
            //    var item = cachedData.SingleOrDefault(a => a.Id.Equals(input.RowId));
            //    if (item == null)
            //        return NotFound();

            //    if (input.Column == "Firstname")
            //        item.Firstname = input.Value;
            //    else if (input.Column == "Lastname")
            //        item.Lastname = input.Value;
            //    else if (input.Column == "Email")
            //        item.Email = input.Value;
            //    else if (input.Column == "PhoneNumber")
            //        item.PhoneNumber = input.Value;

            //    cachedData.Add(item);

            //    _memoryCache.Set(input.CacheId, cachedData);
            //}
            return Json(true);
        }

        [HttpPost]
        [ActionType(SystemRouteTypes.Other)]
        [Display(Name = "Save Inline Edit System Translate")]
        [ActionFunction("System Translate", "InlineEditVM")]
        public async Task<IActionResult> SystemTranslateSearchModel(InlineEditVM input)
        {
            if (string.IsNullOrEmpty(input.CacheId))
            {
                var item = await _systemTranslateService.Find(input.RowId);
                if (item == null)
                    return NotFound();

                if (input.Column == "Key")
                    item.Key = input.Value;
                else if (input.Column == "Value")
                    item.Value = input.Value;
                else if (input.Column == "Type")
                    item.Type = Convert.ToInt32(input.Value).GetEnumValue<SystemTranslateTypes>();

                try
                {
                    await _systemTranslateService.Update(item);
                    await SaveChanges();
                }
                catch (Exception e)
                {
                    return StatusCode(500, e.Message);
                }
            }
            else
            {
                var cachedData = _memoryCache.Get<FormViewModel>(input.CacheId);
                var item = cachedData.SystemTranslateList.SingleOrDefault(a => a.RowId.Equals(input.RowId));
                if (item == null)
                    return NotFound();

                if (input.Column == "Key")
                    item.Key = input.Value;
                else if (input.Column == "Value")
                    item.Value = input.Value;
                else if (input.Column == "Type")
                    item.Type = Convert.ToInt32(input.Value).GetEnumValue<SystemTranslateTypes>();

                cachedData.SystemTranslatesChangedId.Add(item.Id);

                _memoryCache.Set(input.CacheId, cachedData);
            }
            return Json(true);
        }

        [HttpPost]
        [ActionType(SystemRouteTypes.Other)]
        [Display(Name = "Save Inline Edit Mass Translation")]
        [ActionFunction("System Translate", "InlineEditVM")]
        public async Task<IActionResult> MassTranslationSearchModel(InlineEditVM input)
        {
            var previousItem = await _systemTranslateService.Find(input.RowId);
            if (previousItem == null)
                return NotFound();

            var data = await _systemTranslateService.GetMassEditData(previousItem.Key, previousItem.LanguageId.Value);

            foreach (var item in data)
            {
                if (input.Column == "Key")
                {
                    if (item.Key.Contains("**"))
                    {
                        item.Key = item.Key.Remove(item.Key.IndexOf("**") + 2);
                        item.Key += input.Value;
                    }
                    else
                        item.Key = input.Value;
                }
                else if (input.Column == "Value")
                    item.Value = input.Value;

                await _systemTranslateService.Update(item);
            }

            try
            {
                await SaveChanges();
            }
            catch (Exception e)
            {
                return StatusCode(500, e.Message);
            }
            return Json(true);
        }

        [HttpPost]
        [ActionType(SystemRouteTypes.Other)]
        [Display(Name = "Save Inline Edit Chat Group Management")]
        [ActionFunction("User Online Chat Group Management", "InlineEditVM")]
        public async Task<IActionResult> MessageGroupSearchModel(InlineEditVM input)
        {
            var item = await _messageGroupService.Find(input.RowId);
            if (item == null)
                return NotFound();

            if (input.Column == "Title")
                item.Title = input.Value;

            try
            {
                await _messageGroupService.Update(item);
                await SaveChanges();
            }
            catch (Exception e)
            {
                return StatusCode(500, e.Message);
            }
            return Json(true);
        }

        [HttpPost]
        [ActionType(SystemRouteTypes.Other)]
        [Display(Name = "Save Inline Edit Chat Group Management")]
        [ActionFunction("User Online Chat Group Management", "InlineEditVM")]
        public async Task<IActionResult> MessagePublicGroupSearchModel(InlineEditVM input)
        {
            var item = await _messageGroupService.Find(input.RowId);
            if (item == null)
                return NotFound();

            if (input.Column == "Title")
                item.Title = input.Value;

            try
            {
                await _messageGroupService.Update(item);
                await SaveChanges();
            }
            catch (Exception e)
            {
                return StatusCode(500, e.Message);
            }
            return Json(true);
        }

        [HttpPost]
        [ActionType(SystemRouteTypes.Other)]
        [Display(Name = "Save Inline Edit System Navigation Type")]
        [ActionFunction("System Navigation Type", "InlineEditVM")]
        public async Task<IActionResult> SystemNavigationMapTypeSearchModel(InlineEditVM input)
        {
            var item = await _systemNavigationMapTypeService.Find(input.RowId);
            if (item == null)
                return NotFound();

            if (input.Column == "Title")
                item.Title = input.Value;

            try
            {
                await _systemNavigationMapTypeService.Update(item);
                await SaveChanges();
            }
            catch (Exception e)
            {
                return StatusCode(500, e.Message);
            }
            return Json(true);
        }

        [HttpPost]
        [ActionType(SystemRouteTypes.Other)]
        [Display(Name = "Save Inline Edit Scheduler Action")]
        [ActionFunction("Scheduler Actions", "InlineEditVM")]
        public async Task<IActionResult> SchedulerActionSearchModel(InlineEditVM input)
        {
            var item = await _schedulerActionService.Find(input.RowId);
            if (item == null)
                return NotFound();

            if (input.Column == "ActionName")
                item.ActionName = input.Value;

            try
            {
                await _schedulerActionService.Update(item);
                await SaveChanges();
            }
            catch (Exception e)
            {
                return StatusCode(500, e.Message);
            }
            return Json(true);
        }

        [HttpPost]
        [ActionType(SystemRouteTypes.Other)]
        [Display(Name = "Save Inline Edit Scheduler Plan")]
        [ActionFunction("Scheduler Plans", "InlineEditVM")]
        public async Task<IActionResult> SchedulerPlanSearchModel(InlineEditVM input)
        {
            var item = await _schedulerPlanService.Find(input.RowId);
            if (item == null)
                return NotFound();

            if (input.Column == "Title")
                item.Title = input.Value;

            try
            {
                await _schedulerPlanService.Update(item);
                await SaveChanges();
            }
            catch (Exception e)
            {
                return StatusCode(500, e.Message);
            }
            return Json(true);
        }

        [HttpPost]
        [ActionType(SystemRouteTypes.Other)]
        [Display(Name = "Save Inline Edit System Models")]
        [ActionFunction("System Models", "InlineEditVM")]
        public async Task<IActionResult> SystemModelSearchModel(InlineEditVM input)
        {
            var item = await _systemModelService.Find(input.RowId);
            if (item == null)
                return NotFound();

            if (input.Column == "Name")
                item.Name = input.Value;

            try
            {
                await _systemModelService.Update(item);
                await SaveChanges();
            }
            catch (Exception e)
            {
                return StatusCode(500, e.Message);
            }
            return Json(true);
        }

        [HttpPost]
        [ActionType(SystemRouteTypes.Other)]
        [Display(Name = "Save Inline Edit System Model Properties")]
        [ActionFunction("System Model Properties", "InlineEditVM")]
        public async Task<IActionResult> SystemModelPropertySearchModel(InlineEditVM input)
        {
            var item = await _systemModelPropertyService.Find(input.RowId);
            if (item == null)
                return NotFound();

            if (input.Column == "Name")
                item.Name = input.Value;

            try
            {
                await _systemModelPropertyService.Update(item);
                await SaveChanges();
            }
            catch (Exception e)
            {
                return StatusCode(500, e.Message);
            }
            return Json(true);
        }

        [HttpPost]
        [ActionType(SystemRouteTypes.Other)]
        [Display(Name = "Save Inline Edit Support Ticketing Supporter")]
        [ActionFunction("Ticket Supporters", "InlineEditVM")]
        public async Task<IActionResult> SupportTicketingSupporterSearchModel(InlineEditVM input)
        {
            var item = await _supportTicketingSupporterService.Find(input.RowId);
            if (item == null)
                return NotFound();

            if (input.Column == "NickName")
                item.NickName = input.Value;

            try
            {
                await _supportTicketingSupporterService.Update(item);
                await SaveChanges();
            }
            catch (Exception e)
            {
                return StatusCode(500, e.Message);
            }
            return Json(true);
        }

        [HttpPost]
        [ActionType(SystemRouteTypes.Other)]
        [Display(Name = "Save Inline Edit Support Ticketing Type")]
        [ActionFunction("Support Ticketing Types", "InlineEditVM")]
        public async Task<IActionResult> SupportTicketingTypeSearchModel(InlineEditVM input)
        {
            var item = await _supportTicketingTypeService.Find(input.RowId);
            if (item == null)
                return NotFound();

            if (input.Column == "CloseTicketAfterHours")
                item.CloseTicketAfterHours = Convert.ToInt32(input.Value);
            else if (input.Column == "Title")
                item.Title = input.Value;

            try
            {
                await _supportTicketingTypeService.Update(item);
                await SaveChanges();
            }
            catch (Exception e)
            {
                return StatusCode(500, e.Message);
            }
            return Json(true);
        }

        [HttpPost]
        [ActionType(SystemRouteTypes.Other)]
        [Display(Name = "Security Route List")]
        [ActionFunction("System Security Route", "InlineEditVM")]
        public async Task<IActionResult> SystemRouteSearchModel(InlineEditVM input)
        {
            var item = await _systemRouteService.Find(input.RowId);
            if (item == null)
                return NotFound();

            if (input.Column == "DisplayName")
                item.DisplayName = input.Value;
            else if (input.Column == "ControllerName")
                item.ControllerName = input.Value;
            else if (input.Column == "ActionName")
                item.ActionName = input.Value;
            else if (input.Column == "QueryString")
                item.QueryString = input.Value;

            try
            {
                await _systemRouteService.Update(item);
                await SaveChanges();
            }
            catch (Exception e)
            {
                return StatusCode(500, e.Message);
            }
            return Json(true);
        }

        [HttpPost]
        [ActionType(SystemRouteTypes.Other)]
        [Display(Name = "Save Inline Edit System Report Connection")]
        [ActionFunction("System Report Connection", "InlineEditVM")]
        public async Task<IActionResult> SystemReportConnectionSearchModel(InlineEditVM input)
        {
            var item = await _systemReportConnection.Find(input.RowId);
            if (item == null)
                return NotFound();

            if (input.Column == "Title")
                item.Title = input.Value;
            else if (input.Column == "DatabaseType")
                item.DatabaseType = Convert.ToInt32(input.Value).GetEnumValue<SystemReportDatabaseType>();
            else if (input.Column == "ConnectionString")
                item.ConnectionString = input.Value;

            try
            {
                await _systemReportConnection.Update(item);
                await SaveChanges();
            }
            catch (Exception e)
            {
                return StatusCode(500, e.Message);
            }
            return Json(true);
        }

        [HttpPost]
        [ActionType(SystemRouteTypes.Other)]
        [Display(Name = "Save Inline Edit System Report Query Data")]
        [ActionFunction("System Report Query Data", "InlineEditVM")]
        public async Task<IActionResult> SystemReportQueryDataSearchModel(InlineEditVM input)
        {
            var item = await _systemReportQueryDataService.Find(input.RowId);
            if (item == null)
                return NotFound();

            if (input.Column == "Title")
                item.Title = input.Value;
            else if (input.Column == "QueryString")
                item.QueryString = input.Value;

            try
            {
                await _systemReportQueryDataService.Update(item);
                await SaveChanges();
            }
            catch (Exception e)
            {
                return StatusCode(500, e.Message);
            }
            return Json(true);
        }

        [HttpPost]
        [ActionType(SystemRouteTypes.Other)]
        [Display(Name = "Save Inline Edit System Report List Parameter Detail")]
        [ActionFunction("System Report List Parameter Detail", "InlineEditVM")]
        public async Task<IActionResult> SystemReportListParameterDetailSearchModel(InlineEditVM input)
        {
            var item = await _systemReportListParameterDetailService.Find(input.RowId);
            if (item == null)
                return NotFound();

            if (input.Column == "ListKey")
                item.ListKey = input.Value;
            else if (input.Column == "ListValue")
                item.ListValue = input.Value;

            try
            {
                await _systemReportListParameterDetailService.Update(item);
                await SaveChanges();
            }
            catch (Exception e)
            {
                return StatusCode(500, e.Message);
            }
            return Json(true);
        }

        [HttpPost]
        [ActionType(SystemRouteTypes.Other)]
        [Display(Name = "Save Inline Edit System Report List Parameter")]
        [ActionFunction("System Report List Parameter", "InlineEditVM")]
        public async Task<IActionResult> SystemReportListParameterSearchModel(InlineEditVM input)
        {
            var item = await _systemReportListParameter.Find(input.RowId);
            if (item == null)
                return NotFound();

            if (input.Column == "Title")
                item.Title = input.Value;

            try
            {
                await _systemReportListParameter.Update(item);
                await SaveChanges();
            }
            catch (Exception e)
            {
                return StatusCode(500, e.Message);
            }
            return Json(true);
        }

        [HttpPost]
        [ActionType(SystemRouteTypes.Other)]
        [Display(Name = "Save Inline Edit System Report Parameter")]
        [ActionFunction("System Report Parameter", "InlineEditVM")]
        public async Task<IActionResult> SystemReportParameterSearchModel(InlineEditVM input)
        {
            var item = await _systemReportParameterService.Find(input.RowId);
            if (item == null)
                return NotFound();

            if (input.Column == "Title")
                item.Title = input.Value;
            else if (input.Column == "ParameterType")
                item.ParameterType = Convert.ToInt32(input.Value).GetEnumValue<SystemReportParameterType>();

            try
            {
                await _systemReportParameterService.Update(item);
                await SaveChanges();
            }
            catch (Exception e)
            {
                return StatusCode(500, e.Message);
            }
            return Json(true);
        }

    }
}
