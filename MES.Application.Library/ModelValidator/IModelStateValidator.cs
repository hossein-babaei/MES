using MES.Application.Library.PresentationNotifier;
using System.Collections.Generic;

namespace MES.Application.Library.ModelValidator
{
    public interface IModelStateValidator
    {
        List<PresentationNotifierModel> ValidateCreate<Model>(Model item) where Model : class;
        List<PresentationNotifierModel> ValidateUpdate<Model>(Model item) where Model : class;
    }
}
