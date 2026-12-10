using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace Noo.Nui
{
    public class DragManipulator : PointerManipulator
    {
        private const float MinVisibleSize = 32f;
        private readonly VisualElement dragTarget;
        private Vector2 startTargetPosition;
        private Rect startWindowBounds;
        private Vector2 startPointerPosition;
        protected bool isActive;
        private int pointerId;
        private readonly Action onDrag;

        public DragManipulator(VisualElement dragTarget, Action onDrag = null)
        {
            this.dragTarget = dragTarget;
            this.onDrag = onDrag;

            pointerId = -1;
            activators.Add(new ManipulatorActivationFilter { button = MouseButton.LeftMouse });
            isActive = false;
        }

        protected override void RegisterCallbacksOnTarget()
        {
            target.RegisterCallback<PointerDownEvent>(OnPointerDown);
            target.RegisterCallback<PointerMoveEvent>(OnPointerMove);
            target.RegisterCallback<PointerUpEvent>(OnPointerUp);
        }

        protected override void UnregisterCallbacksFromTarget()
        {
            target.UnregisterCallback<PointerDownEvent>(OnPointerDown);
            target.UnregisterCallback<PointerMoveEvent>(OnPointerMove);
            target.UnregisterCallback<PointerUpEvent>(OnPointerUp);
        }

        protected void OnPointerDown(PointerDownEvent e)
        {
            if (isActive)
            {
                e.StopImmediatePropagation();
                return;
            }

            if (dragTarget != null && CanStartManipulation(e))
            {
                startTargetPosition = new Vector2(dragTarget.resolvedStyle.left, dragTarget.resolvedStyle.top);
                var documentRoot = dragTarget.parent;
                var windowRect = new Rect(Vector2.zero, dragTarget.layout.size);
                startWindowBounds = dragTarget.ChangeCoordinatesTo(documentRoot, windowRect);
                startPointerPosition = documentRoot.WorldToLocal(e.position);
                pointerId = e.pointerId;

                isActive = true;
                target.CapturePointer(pointerId);
                dragTarget.AddToClassList("dragging");
                e.StopPropagation();
            }
        }

        protected void OnPointerMove(PointerMoveEvent e)
        {
            if (!isActive || e.pointerId != pointerId || !target.HasPointerCapture(pointerId))
                return;

            var documentRoot = dragTarget.parent;
            var bounds = documentRoot.contentRect;
            var diff = documentRoot.WorldToLocal(e.position) - startPointerPosition;
            float visibleWidth = Mathf.Min(MinVisibleSize, Mathf.Min(bounds.width, startWindowBounds.width));
            float visibleHeight = Mathf.Min(MinVisibleSize, Mathf.Min(bounds.height, startWindowBounds.height));
            diff.x = Mathf.Clamp(diff.x, bounds.xMin + visibleWidth - startWindowBounds.xMax,
                bounds.xMax - visibleWidth - startWindowBounds.xMin);
            diff.y = Mathf.Clamp(diff.y, bounds.yMin + visibleHeight - startWindowBounds.yMax,
                bounds.yMax - visibleHeight - startWindowBounds.yMin);

            dragTarget.style.left = startTargetPosition.x + diff.x;
            dragTarget.style.top = startTargetPosition.y + diff.y;
            e.StopPropagation();
        }

        protected void OnPointerUp(PointerUpEvent e)
        {
            if (!isActive || !target.HasPointerCapture(pointerId) || !CanStopManipulation(e))
                return;

            isActive = false;
            target.ReleaseMouse();
            dragTarget.RemoveFromClassList("dragging");
            e.StopPropagation();

            onDrag?.Invoke();
        }
    }
}
