using AutoMapper;
using MediatR;
using MES.Domain.Commands.Workflow.WorkflowMessage;
using MES.Domain.Interfaces.Workflow;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace MES.Domain.CommandHandlers.Workflow.WorkflowMessage
{
    //public class GetWorkflowMessageSidebarHandler : IRequestHandler<GetWorkflowMessageSidebarCommand, IQueryable<GetWorkflowMessageSidebarCommand>>
    //{
    //    private readonly IMapper _mapper;
    //    private readonly IWorkflowMessageRepository _repository;

    //    public GetWorkflowMessageSidebarHandler(IMapper mapper, IWorkflowMessageRepository repository)
    //    {
    //        _mapper = mapper;
    //        _repository = repository;
    //    }

    //    public Task<IQueryable<GetWorkflowMessageSidebarCommand>> Handle(GetWorkflowMessageSidebarCommand request, CancellationToken cancellationToken)
    //    {
    //        _repository.GetWorkflowSidebarMessages();
    //    }
    //}
}
