using MediatR;
using MES.Application.Library.Messages;
using MES.Application.Library.PresentationNotifier;
using MES.Domain.Base.Interfaces;
using MES.Domain.Commands.SupportTicketing.SupportTicketingSupporter.Custom;
using MES.Domain.Interfaces.SupportTicketing;
using MES.Domain.Interfaces.System;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace MES.Domain.CommandHandlers.SupportTicketing.SupportTicketingSupporter.Custom
{
    public class CreateSupportTicketingSupporterCustomHandler : IRequestHandler<CreateSupportTicketingSupporterCustomCommand, List<PresentationNotifierModel>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IPresentationNotifier _notifier;
        private readonly ISupportTicketingSupporterRepository _repository;
        private readonly ISystemUserRepository _userRepository;
        private readonly ISystemFunctionRepository _systemFunctionRepository;

        public CreateSupportTicketingSupporterCustomHandler(IUnitOfWork unitOfWork, IPresentationNotifier notifier, ISupportTicketingSupporterRepository repository, ISystemUserRepository userRepository, ISystemFunctionRepository systemFunctionRepository)
        {
            _unitOfWork = unitOfWork;
            _notifier = notifier;
            _repository = repository;
            _userRepository = userRepository;
            _systemFunctionRepository = systemFunctionRepository;
        }

        public async Task<List<PresentationNotifierModel>> Handle(CreateSupportTicketingSupporterCustomCommand request, CancellationToken cancellationToken)
        {
            var user = await _userRepository.Get().AsNoTracking().FirstOrDefaultAsync(a => a.Id.Equals(request.UserId));

            if (user == null) 
            {
                _notifier.RaiseError("Error", string.Format(ErrorMessage.ItemNotFoundWithItemName, "User"));
                return await Task.FromResult(_notifier.GetAll());
            }

            if (string.IsNullOrWhiteSpace(request.NickName))
                request.NickName = user.Firstname + " " + user.Lastname;

            var supporter = new Models.SupportTicketingSupporter
            {
                NickName = request.NickName,
                UserId = request.UserId
            };

            supporter.SupportTicketingSupporterAccesses_SupporterId = new List<Models.SupportTicketingSupporterAccess>();

            var functionIdList = request.FunctionIds.Split(',').Select(long.Parse).ToList();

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

            try
            {
                await _unitOfWork.CommitAsync();
            }
            catch (Exception)
            {
                throw;
            }

            return await Task.FromResult(_notifier.GetAll());
        }
    }
}
