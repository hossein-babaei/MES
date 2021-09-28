using MES.Domain.Commands.University;
using MES.Domain.Interfaces.University;
using MES.Domain.Models.University;
using MediatR;
using System.Threading;
using System.Threading.Tasks;
using MES.Application.Library.PresentationNotifier;
using System.Collections.Generic;
using MES.Application.Library.Localizer;

namespace MES.Domain.CommandHandlers.University
{
    public class CourseCommandHandler : IRequestHandler<CreateCourseCommand, List<PresentationNotifierModel>>
    {
        private readonly ILocalizer _localizer;
        private readonly IPresentationNotifier _notifier;
        private readonly ICourseRepository _courseRepository;

        public CourseCommandHandler(ILocalizer localizer, IPresentationNotifier notifier, ICourseRepository courseRepository)
        {
            _localizer = localizer;
            _notifier = notifier;
            _courseRepository = courseRepository;
        }

        public async Task<List<PresentationNotifierModel>> Handle(CreateCourseCommand request, CancellationToken cancellationToken)
        {
            var course = new Course()
            {
                Name = request.Name,
                Description = request.Description,
                ImageUrl = request.ImageUrl
            };

            _courseRepository.Add(course);

            return _notifier.GetAll();
        }
    }
}
