using MediatR;
using MES.Application.Library.PresentationNotifier;
using MES.Domain.Base.Interfaces;
using MES.Domain.Commands.System.SystemTranslate.Custom;
using MES.Domain.Interfaces.System;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace MES.Domain.CommandHandlers.System.SystemTranslate.Custom
{
    public class GroupAnnotationUpdateHandler : IRequestHandler<GroupAnnotationUpdateCommand, List<PresentationNotifierModel>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IPresentationNotifier _notifier;
        private readonly ISystemTranslateRepository _repository;

        public GroupAnnotationUpdateHandler(IUnitOfWork unitOfWork, IPresentationNotifier notifier, ISystemTranslateRepository repository)
        {
            _unitOfWork = unitOfWork;
            _notifier = notifier;
            _repository = repository;
        }

        public async Task<List<PresentationNotifierModel>> Handle(GroupAnnotationUpdateCommand request, CancellationToken cancellationToken)
        {
            var arr = request.IdList.Split(',');
            List<long> ids = new();
            foreach (var item in arr)
            {
                ids.Add(Convert.ToInt64(item));
            }

            var data = await _repository.Get().Where(a => ids.Contains(a.Id)).ToListAsync();
            foreach (var item in data)
            {
                item.Value = request.NewTranslate;
                _repository.Update(item);
            }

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
