using Scrapbook.Core.Elements;

namespace Scrapbook.UI.Board.Operations.Elements.Models
{
    public class SizedElementsBoardOperationModel : IBoardOperationModel
    {
        public SizedElement[] Elements;

        public SizedElementsBoardOperationModel(params SizedElement[] elements)
        {
            Elements = elements;
        }
    }
}
