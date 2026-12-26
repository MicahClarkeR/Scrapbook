using Scrapbook.Core.Documents;
using Scrapbook.Core.Elements;
using Scrapbook.Editing.Operations.Interfaces;

namespace Scrapbook.Editing.Operations.Element
{
    [Obsolete]
    public class RenameElementOperation(string name, Guid id) : ValueReplacementOperation<string>(name, id)
    {
        public override string Description => "Rename an Element with the given Id to the given name.";

        public override async Task Execute(BoardDocument document)
        {
            BoardElement? element = document.Elements.Get(Id);

            if (element == null)
                return;

            //element.Name = NewValue;
        }

        public override async Task Undo(BoardDocument document)
        {
            BoardElement? element = document.Elements.Get(Id);

            if (element == null || OldValue == null)
                return;

            //element.Name = OldValue;
        }
    }
}
