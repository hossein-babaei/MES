using MediatR;
using MES.Application.Library.Enums;
using MES.Application.Library.PresentationNotifier;
using MES.Domain.Base.Interfaces;
using MES.Domain.Commands.System.SystemTranslate.Custom;
using MES.Domain.Interfaces.System;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace MES.Domain.CommandHandlers.System.SystemTranslate.Custom
{
    public class GroupAnnotationUpdateHandler : IRequestHandler<GroupAnnotationUpdateCommand, List<PresentationNotifierModel>>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly IPresentationNotifier _presentationNotifier;
        private readonly ISystemTranslateRepository _repository;

        public GroupAnnotationUpdateHandler(IUnitOfWork unitOfWork, IPresentationNotifier presentationNotifier, ISystemTranslateRepository repository)
        {
            _unitOfWork = unitOfWork;
            _presentationNotifier = presentationNotifier;
            _repository = repository;
        }

        public async Task<List<PresentationNotifierModel>> Handle(GroupAnnotationUpdateCommand request, CancellationToken cancellationToken)
        {
            throw new NotImplementedException();
        }
    }
}
