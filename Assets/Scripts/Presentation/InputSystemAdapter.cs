using UnityEngine;
using UnityEngine.InputSystem;
using Application.Events;
using Domain.Gameplay.Models;
using MessagePipe;
using VContainer;

namespace Presentation.Input
{
    public class InputSystemAdapter : MonoBehaviour  // ToDo: to servicess?
    {
        [Inject] private IPublisher<PointerClickedEvent> _pointerPublisher;
        [Inject] private IPublisher<PointerHoverEvent> _pointerHoverPublisher;

        private InputActions _input;
        private Vector2 _prevHoverPos;

        private void Awake()
        {
            _input = new InputActions();
            _input.UI.ClickUp.performed += OnClickUp;
            _input.UI.ClickDown.performed += ClickDown;
            _input.UI.Point.performed += OnMoveMouse;
            _input.Enable();
        }

        private void OnMoveMouse(InputAction.CallbackContext obj)
        {
            var mousepos = GetMousePosition();
            var gridPos = GetGridMousePosition();
            if (mousepos.HasValue && _prevHoverPos != mousepos.Value && gridPos.HasValue)
            {
                _pointerHoverPublisher.Publish(new PointerHoverEvent(mousepos.Value, gridPos.Value));
                _prevHoverPos = mousepos.Value;
            }
        }
        
        private void OnClickUp(InputAction.CallbackContext ctx)
        {
            var mousepos = GetGridMousePosition();
            if (mousepos.HasValue)
            {
                _pointerPublisher.Publish(new PointerClickedEvent(mousepos.Value, true));
            }
        }
        
        private void ClickDown(InputAction.CallbackContext ctx)
        {
            var mousepos = GetGridMousePosition();
            if (mousepos.HasValue)
            {
                _pointerPublisher.Publish(new PointerClickedEvent(mousepos.Value, false));
            }
        }

        private GridPosition? GetGridMousePosition()
        {
            Ray ray = Camera.main.ScreenPointToRay(UnityEngine.Input.mousePosition);
            RaycastHit hit;
            
            if (Physics.Raycast(ray, out hit, Mathf.Infinity))
            {
                var cellView = hit.collider.gameObject.GetComponent<CellView>();
                return new GridPosition(cellView.X, cellView.Y);
            }

            return null;
        }
        
        private Vector2? GetMousePosition()
        {
            Ray ray = Camera.main.ScreenPointToRay(UnityEngine.Input.mousePosition);
            RaycastHit hit;
            
            if (Physics.Raycast(ray, out hit, Mathf.Infinity))
            {
                
                return new Vector2(hit.point.x, hit.point.y);;
            }

            return null;
        }
    }
}