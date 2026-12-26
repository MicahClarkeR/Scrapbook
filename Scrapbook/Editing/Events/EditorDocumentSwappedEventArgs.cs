using Scrapbook.Core.Documents;

namespace Scrapbook.Editing.Events
{
    public class EditorDocumentSwappedEventArgs : EventArgs
    {
        public readonly BoardDocument Document;

        public EditorDocumentSwappedEventArgs(BoardDocument document)
        {
            Document = document;
        }
    }
}
