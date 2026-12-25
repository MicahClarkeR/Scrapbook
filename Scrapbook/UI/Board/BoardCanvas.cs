using Scrapbook.Core.Configuration;
using Scrapbook.Core.Elements;
using Scrapbook.Core.Geometry;
using Scrapbook.Core.Geometry.Utilities;
using Scrapbook.Core.Mathematics;
using Scrapbook.Core.Properties;
using Scrapbook.Core.Properties.Interaction;
using Scrapbook.Core.Properties.Values;
using Scrapbook.Editing;
using Scrapbook.Editing.Services;
using Scrapbook.Helper;
using Scrapbook.UI.Handles;
using Scrapbook.UI.Selection;
using Scrapbook.UI.Selection.Events;
using Scrapbook.UI.Utilities;
using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Xml.Linq;

namespace Scrapbook.UI.Board
{
    public sealed class BoardCanvas : Canvas, ISelectable
    {
        private readonly BoardEditorSession Session;

        private MoveHandle? _move = null;
        private List<FrameworkElement> _selectedElements = [];

        public BoardCanvas(BoardEditorSession session) : base()
        {
            Session = session;
        }

        protected override void OnInitialized(EventArgs e)
        {
            base.OnInitialized(e);

            Width = Session.Document.Canvas.Width;
            Height = Session.Document.Canvas.Height;
            Background = Session.Document.Canvas.Background.ToBrush();

            AllowDrop = true;

            ContextMenu = ContextMenuBuilder.Create()
                .Add("Add Image", async (sender, args) => { await Session.Editor.ImportImageAsync(); })
                .Add("Paste", async (sender, args) => { await Session.Editor.PasteImageAsync(); })
                .Build();

            RegisterHotkeys();
        }

        public PropertyDictionary? GetProperties(BoardEditorService service)
        {
            var dict = new PropertyDictionary();

            dict.Add("Canvas", new SizeValue(Session.Document.Canvas.ToSize(), (s, e) =>
            {
                var size = (Size2D) e.NewValue;

                Width = size.Width;
                Height = size.Height;
            }));

            GroupValue group = new GroupValue();
            GroupValue layoutGroup = new GroupValue();
            GroupValue marginGroup = new GroupValue();
            
            layoutGroup.AddOrUpdate("X",       new IntValue        ((int) Session.Document.Canvas.AutoSortDimensions.X,    (s, e) => Session.Document.Canvas.AutoSortDimensions.X = (uint) ((IntValue) e.NewValue).Value));
            layoutGroup.AddOrUpdate("Y",       new IntValue        ((int) Session.Document.Canvas.AutoSortDimensions.Y,    (s, e) => Session.Document.Canvas.AutoSortDimensions.Y = (uint) ((IntValue) e.NewValue).Value));
            marginGroup.AddOrUpdate("X",       new IntValue        ((int) Session.Document.Canvas.AutoSortMargin.X,        (s, e) => Session.Document.Canvas.AutoSortMargin.X = (uint) ((IntValue) e.NewValue).Value));
            marginGroup.AddOrUpdate("Y",       new IntValue        ((int) Session.Document.Canvas.AutoSortMargin.Y,        (s, e) => Session.Document.Canvas.AutoSortMargin.Y = (uint) ((IntValue) e.NewValue).Value));
            
            group.AddOrUpdate("Auto Layout",        new ButtonProperty  ("Auto Layout",                                         (s, e) => AutoLayout()));
            group.AddOrUpdate("Layout Dimension",   layoutGroup);
            group.AddOrUpdate("Margin",             marginGroup);
            
            dict.Add("Auto Layout Configuration",   group);

            return dict;
        }

        public void AutoLayout()
        {
            List<SizedElement> elements = Session.Document.Elements.GetAllInOrder<SizedElement>();
            TypeVector<uint, uint> dimensions = Session.Document.Canvas.AutoSortDimensions;
            TypeVector<uint, uint> margin = Session.Document.Canvas.AutoSortMargin;
            CanvasDefinition.SortDirection direction = Session.Document.Canvas.GetAutoSortDirection();
            uint count = MathHelper.Maximum(dimensions.X, dimensions.Y);

            PositionSorter.Sort(count, direction, margin.X, margin.Y, [.. elements]);
        }

        protected override void OnMouseMove(MouseEventArgs e)
        {
            base.OnMouseMove(e);

            var source = e.Source as FrameworkElement;

            if (source == this || source == null || source is not FrameworkElement || source.DataContext is not BoardElement)
            {
                return;
            }
            if (_move == null && e.LeftButton == MouseButtonState.Pressed)
            {
                _selectedElements = [source];
                var left = Canvas.GetLeft(source);
                var top = Canvas.GetTop(source);
                var position = new Point(left, top);

                _move = new MoveHandle(this, source);
                _move.Moved += HandleMoved;
                _move.MoveFinished += async(s, e) => await HandleMoveFinished(s, e);
            }
            if (e.MiddleButton == MouseButtonState.Pressed)
            {

            }
        }

        private void HandleMoved(object? sender, Handles.Events.HandleMovedEventArgs e)
        {
            foreach (var element in _selectedElements)
            {
                if (element.DataContext is not VisualElement selected)
                    continue;

                var position = selected.DisplayPosition;
                var movedPosition = MathHelper.Add(position, e.Distance);

                if (movedPosition.X < 0)
                    movedPosition.X = 0;

                if (movedPosition.Y < 0)
                    movedPosition.Y = 0;

                if (movedPosition.X + element.ActualWidth > ActualWidth)
                    movedPosition.X = ActualWidth - element.ActualWidth;

                if (movedPosition.Y + element.ActualHeight > ActualHeight)
                    movedPosition.Y = ActualHeight - element.ActualHeight;

                MoveElement(element, movedPosition);
            }
        }

        private void MoveElement(FrameworkElement element, Point position)
        {
            if (element.DataContext is not VisualElement boardElement)
                return;

            boardElement.VisualPosition = position;
        }

        private async Task HandleMoveFinished(object? sender, Handles.Events.HandleFinishedMovingEventArgs e)
        {
            if (_move == null)
                return;

            foreach (var element in _selectedElements)
            {
                if (element.DataContext is not BoardElement boardElement)
                    return;

                await Session.Editor.Elements.MoveElementAsync(_move.TotalCursorDistance, boardElement.Id);
            }

            _move.Moved -= HandleMoved;
            _move = null;
        }

        protected override void OnMouseLeftButtonUp(MouseButtonEventArgs e)
        {
            base.OnMouseLeftButtonUp(e);

            if (e.Source == this)
                Session.Editor.CurrentSelection.Clear();
        }

        #region Hotkeys

        private void RegisterHotkeys()
        {
            HotkeyDetector.Register(Key.V, ModifierKeys.Control, HandlePaste);
        }

        private void HandlePaste(object sender, KeyEventArgs e)
        {
            Session.Editor.PasteImageAsync();
        }

        #endregion Hotkeys
    }
}
