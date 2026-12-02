using System;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using LifeBalance.Avalonia.Models;
using LifeBalance.Avalonia.ViewModels.Productivity;

namespace LifeBalance.Avalonia.Views.Productivity.Tasks
{
    public partial class TasksView : UserControl
    {
        private const string TaskDragFormat = "LifeBalance.TaskItem";
        private const double DragThreshold = 6.0;

        private Point? _dragStartPoint;
        private TaskItemModel _dragCandidate;
        private bool _isDragging;

        public TasksView()
        {
            InitializeComponent();
        }

        private void ColumnBorder_Loaded(object sender, RoutedEventArgs e)
        {
            if (sender is not Border border || border.Tag is true)
                return;

            border.Tag = true;
            border.AddHandler(DragDrop.DragOverEvent, Column_DragOver);
            border.AddHandler(DragDrop.DragLeaveEvent, Column_DragLeave);
            border.AddHandler(DragDrop.DropEvent, Column_Drop);
        }

        private void TaskCard_Loaded(object sender, RoutedEventArgs e)
        {
            if (sender is not Border border || border.Tag is true)
                return;

            border.Tag = true;
            border.PointerPressed += TaskCard_PointerPressed;
            border.PointerMoved += TaskCard_PointerMoved;
            border.PointerReleased += TaskCard_PointerReleased;
            border.AddHandler(DragDrop.DragOverEvent, TaskCard_DragOver);
            border.AddHandler(DragDrop.DragLeaveEvent, TaskCard_DragLeave);
            border.AddHandler(DragDrop.DropEvent, TaskCard_Drop);
        }

        private void TaskCard_PointerPressed(object sender, PointerPressedEventArgs e)
        {
            if (sender is not Border border || border.DataContext is not TaskItemModel task)
                return;

            // Do not hijack button clicks inside the card
            if (e.Source is Control ctrl && FindAncestorButton(ctrl) != null)
                return;

            if (e.GetCurrentPoint(border).Properties.IsLeftButtonPressed)
            {
                _dragStartPoint = e.GetPosition(this);
                _dragCandidate = task;
                _isDragging = false;
            }
        }

        private async void TaskCard_PointerMoved(object sender, PointerEventArgs e)
        {
            if (_isDragging || _dragStartPoint == null || _dragCandidate == null)
                return;

            if (!e.GetCurrentPoint(this).Properties.IsLeftButtonPressed)
            {
                ResetDragState();
                return;
            }

            Point current = e.GetPosition(this);
            Vector delta = current - _dragStartPoint.Value;
            if (Math.Abs(delta.X) < DragThreshold && Math.Abs(delta.Y) < DragThreshold)
                return;

            _isDragging = true;
            var task = _dragCandidate;
            var data = new DataObject();
            data.Set(TaskDragFormat, task);

            try
            {
                await DragDrop.DoDragDrop(e, data, DragDropEffects.Move);
            }
            finally
            {
                ResetDragState();
            }
        }

        private void TaskCard_PointerReleased(object sender, PointerReleasedEventArgs e)
        {
            if (!_isDragging)
                ResetDragState();
        }

        private void Column_DragOver(object sender, DragEventArgs e)
        {
            if (sender is not Border border || !e.Data.Contains(TaskDragFormat))
            {
                e.DragEffects = DragDropEffects.None;
                return;
            }

            e.DragEffects = DragDropEffects.Move;
            if (!border.Classes.Contains("dragOver"))
                border.Classes.Add("dragOver");
        }

        private void Column_DragLeave(object sender, DragEventArgs e)
        {
            if (sender is Border border)
                border.Classes.Remove("dragOver");
        }

        private async void Column_Drop(object sender, DragEventArgs e)
        {
            if (sender is not Border border)
                return;

            border.Classes.Remove("dragOver");

            if (e.Data.Get(TaskDragFormat) is not TaskItemModel draggedTask ||
                border.DataContext is not TaskColumnModel targetColumn ||
                DataContext is not TasksViewModel vm)
            {
                return;
            }

            e.Handled = true;
            await vm.MoveOrReorderTaskAsync(draggedTask.Id, targetColumn.Id, null);
        }

        private void TaskCard_DragOver(object sender, DragEventArgs e)
        {
            if (sender is not Border border ||
                e.Data.Get(TaskDragFormat) is not TaskItemModel dragged ||
                border.DataContext is not TaskItemModel target ||
                dragged.Id == target.Id)
            {
                return;
            }

            e.DragEffects = DragDropEffects.Move;
            if (!border.Classes.Contains("dragOver"))
                border.Classes.Add("dragOver");
            e.Handled = true;
        }

        private void TaskCard_DragLeave(object sender, DragEventArgs e)
        {
            if (sender is Border border)
                border.Classes.Remove("dragOver");
        }

        private async void TaskCard_Drop(object sender, DragEventArgs e)
        {
            if (sender is not Border border)
                return;

            border.Classes.Remove("dragOver");

            if (e.Data.Get(TaskDragFormat) is not TaskItemModel draggedTask ||
                border.DataContext is not TaskItemModel targetTask ||
                draggedTask.Id == targetTask.Id ||
                DataContext is not TasksViewModel vm)
            {
                return;
            }

            TaskColumnModel targetColumn = null;
            int targetIndex = 0;

            foreach (var col in vm.Columns)
            {
                int idx = col.Tasks.IndexOf(targetTask);
                if (idx >= 0)
                {
                    targetColumn = col;
                    targetIndex = idx;
                    break;
                }
            }

            if (targetColumn == null)
                return;

            e.Handled = true;
            await vm.MoveOrReorderTaskAsync(draggedTask.Id, targetColumn.Id, targetIndex);
        }

        private void ResetDragState()
        {
            _dragStartPoint = null;
            _dragCandidate = null;
            _isDragging = false;
        }

        private static Button FindAncestorButton(Control control)
        {
            Control current = control;
            while (current != null)
            {
                if (current is Button btn)
                    return btn;
                current = current.Parent as Control;
            }
            return null;
        }
    }
}
