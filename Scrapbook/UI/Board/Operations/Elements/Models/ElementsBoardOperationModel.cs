using Scrapbook.Core.Elements;

namespace Scrapbook.UI.Board.Operations.Elements.Models
{
    public class ElementsBoardOperationModel : IBoardOperationModel
    {
        public VisualElement[] Elements;

        public ElementsBoardOperationModel(params VisualElement[] elements)
        {
            Elements = elements;
        }
    }
}
