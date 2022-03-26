using MediatR;
using MES.Application.Library.Messages;
using MES.Application.Library.PresentationNotifier;
using MES.Domain.Commands.SupportTicketing.SupportTicketingSupporter.Custom;
using MES.Domain.Interfaces.SupportTicketing;
using MES.Domain.Interfaces.System;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace MES.Domain.CommandHandlers.SupportTicketing.SupportTicketingSupporter.Custom
{
    public class EditSupportTicketingSupporterCustomHandler : IRequestHandler<EditSupportTicketingSupporterCustomCommand, List<PresentationNotifierModel>>
    {
        private readonly IPresentationNotifier _notifier;
        private readonly ISupportTicketingSupporterRepository _repository;
        private readonly ISupportTicketingSupporterAccessRepository _supportTicketingSupporterAccessRepository;
        private readonly ISystemUserRepository _systemUserRepository;
        private readonly ISystemFunctionRepository _systemFunctionRepository;

        public EditSupportTicketingSupporterCustomHandler(IPresentationNotifier notifier, ISupportTicketingSupporterRepository repository, ISupportTicketingSupporterAccessRepository supportTicketingSupporterAccessRepository, ISystemUserRepository systemUserRepository, ISystemFunctionRepository systemFunctionRepository)
        {
            _notifier = notifier;
            _repository = repository;
            _supportTicketingSupporterAccessRepository = supportTicketingSupporterAccessRepository;
            _systemUserRepository = systemUserRepository;
            _systemFunctionRepository = systemFunctionRepository;
        }

        public async Task<List<PresentationNotifierModel>> Handle(EditSupportTicketingSupporterCustomCommand request, CancellationToken cancellationToken)
        {
            var supporter = await _repository.Get().AsNoTracking().FirstAsync(a => a.RowId.Equals(request.RowId));
            var supporterAccessList = await _supportTicketingSupporterAccessRepository.Get().AsNoTracking().Where(a => a.SupporterId.Equals(supporter.Id) && !a.ValidTo.HasValue).ToListAsync();

            bool isUserChanged = false;
            if (supporter.UserId != request.UserId)
                isUserChanged = true;

            var functionIdList = request.FunctionIds.Split(',').Select(long.Parse).ToList();

            bool isFunctionsChanged = false;
            //comparing old functions to new
            if (!supporterAccessList.Select(a => a.FunctionId).ToList().OrderBy(a => a).SequenceEqual(functionIdList.OrderBy(a => a)))
                isFunctionsChanged = true;

            if (!isUserChanged && !isFunctionsChanged)
            {
                _notifier.RaiseError("Error", ErrorMessage.ThereIsNoChangesDetected);
                return await Task.FromResult(_notifier.GetAll());
            }

            if (isUserChanged)
            {
                supporter.ValidTo = DateTime.Now;
                _repository.Update(supporter);

                var newUserInfo = await _systemUserRepository.Get().AsNoTracking().FirstOrDefaultAsync(a => a.Id.Equals(request.UserId));
                var newSupporter = new Models.SupportTicketingSupporter
                {
                    NickName = string.IsNullOrWhiteSpace(request.NickName) ? newUserInfo.Firstname + " " + newUserInfo.Lastname : request.NickName,
                    UserId = request.UserId
                };

                newSupporter.SupportTicketingSupporterAccesses_SupporterId = new List<Models.SupportTicketingSupporterAccess>();

                var functions = await _systemFunctionRepository.Get().AsNoTracking().Where(a => functionIdList.Contains(a.Id)).Select(a => new { a.Id, a.SubModuleId }).ToListAsync();
                foreach (var func in functions)
                {
                    supporter.SupportTicketingSupporterAccesses_SupporterId.Add(new Models.SupportTicketingSupporterAccess
                    {
                        FunctionId = func.Id,
                        SubModuleId = func.SubModuleId,
                        SupporterId = supporter.Id
                    });
                }

                _repository.Add(supporter);

                foreach (var item in supporterAccessList)
                {
                    item.ValidTo = DateTime.Now;
                    _supportTicketingSupporterAccessRepository.Update(item);
                }
            }
            else
            {
                if (isFunctionsChanged)
                {
                    List<long> functionsToAdd = new();
                    foreach (var item in functionIdList)
                    {
                        if (!supporterAccessList.Any(a => a.FunctionId.Equals(item)))
                        {
                            functionsToAdd.Add(item);
                        }
                    }

                    if (functionsToAdd.Any())
                    {
                        var functions = await _systemFunctionRepository.Get().AsNoTracking().Where(a => functionsToAdd.Contains(a.Id)).Select(a => new { a.Id, a.SubModuleId }).ToListAsync();
                        foreach (var item in functionsToAdd)
                        {
                            _supportTicketingSupporterAccessRepository.Add(new Models.SupportTicketingSupporterAccess
                            {
                                SubModuleId = functions.Where(a => a.Id.Equals(item)).First().SubModuleId,
                                FunctionId = item,
                                SupporterId = supporter.Id
                            });
                        }
                    }

                    foreach (var item in supporterAccessList)
                    {
                        if (!functionIdList.Contains(item.FunctionId))
                        {
                            item.ValidTo = DateTime.Now;
                            _supportTicketingSupporterAccessRepository.Update(item);
                        }
                    }
                }
            }

            return await Task.FromResult(_notifier.GetAll());

        }
    }
}
