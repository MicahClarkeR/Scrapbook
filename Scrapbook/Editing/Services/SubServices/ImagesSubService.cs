using Scrapbook.Editing.Events;
using Scrapbook.Editing.Operations.Element;

namespace Scrapbook.Editing.Services.SubServices
{
    public sealed class ImagesSubService : BoardService, ISubService
    {
        public ImagesSubService() : base()
        {
        }

        public async Task SetMaintainAspectRatioAsync(bool value, Guid elementId)
        {
            var operation = new SetImageAspectRatioOperation(value, elementId);
            var args = new DocumentChangeEventArgs(DocumentChangeEvent.ElementChanged, elementId);
            await ExecuteOperationAsync(operation, args);
        }
    }
}
