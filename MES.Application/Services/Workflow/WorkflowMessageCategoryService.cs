using AutoMapper;
using AutoMapper.QueryableExtensions;
using MES.Application.Interfaces.Workflow;
using MES.Application.Library.GlobalSearch;
using MES.Application.Library.ModelValidator;
using MES.Application.ViewModels.Workflow;
using MES.Domain.Commands.Workflow.WorkflowMessageCategory;
using MES.Domain.Core.Bus;
using MES.Domain.Interfaces.Workflow;
using MES.Domain.Models.Workflow;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace MES.Application.Services.Workflow
{
    public class WorkflowMessageCategoryService : Service<WorkflowMessageCategory, WorkflowMessageCategoryViewModel, CreateWorkflowMessageCategoryCommand, EditWorkflowMessageCategoryCommand, DeleteWorkflowMessageCategoryCommand>, IWorkflowMessageCategoryService
    {

        private readonly IMapper _autoMapper;
        private readonly IWorkflowMessageCategoryRepository _repository;

        public WorkflowMessageCategoryService(IWorkflowMessageCategoryRepository repository, IMediatorHandler bus, IMapper autoMapper, IModelStateValidator modelValidator, IGlobalSearchService globalSearchService) : base(globalSearchService, modelValidator, repository, bus, autoMapper, new CreateWorkflowMessageCategoryCommand(), new EditWorkflowMessageCategoryCommand(), new DeleteWorkflowMessageCategoryCommand())
        {
            _autoMapper = autoMapper;
            _repository = repository;
        }

        public async Task<List<WorkflowMessageCategoryViewModel>> GetByUserId(string userId)
        {
            return await _repository.Get().Where(a => a.UserId.Equals(userId)).ProjectTo<WorkflowMessageCategoryViewModel>(_autoMapper.ConfigurationProvider).ToListAsync();
        }
    }
}
