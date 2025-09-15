using UnityEngine;
using UnityEngine.InputSystem;
using Application.Events;
using Domain.Gameplay.Models;
using Domain.Rules;
using MessagePipe;
using VContainer;

namespace Infrastructure.Adapters
{
    /// <summary>
    /// Адаптер ввода: обрабатывает клики мыши и преобразует в события сетки.
    /// </summary>
    public class InputSystemAdapter : MonoBehaviour
    {
        [Inject] private IPublisher<PointerClickedEvent> _pointerPublisher;
        [Inject] private IPublisher<PointerHoverEvent> _pointerHowerPublisher;

        private InputActions _input;
        private GridPosition _prevHowerPos;

        private void Awake()
        {
            _input = new InputActions();
            _input.UI.Click.performed += OnClick;
            _input.UI.Point.performed += OnMoveMouse;
            _input.Enable();
        }

        private void OnMoveMouse(InputAction.CallbackContext obj)
        {
            Debug.LogError("OnMoveMouse");
            var mousepos = GetMousePosition();
            if (mousepos.HasValue && _prevHowerPos != mousepos.Value)
            {
                _pointerHowerPublisher.Publish(new PointerHoverEvent(mousepos.Value));
                _prevHowerPos = mousepos.Value;
            }
        }

        private void OnClick(InputAction.CallbackContext ctx)
        {
            var mousepos = GetMousePosition();
            
            if(mousepos.HasValue)
                _pointerPublisher.Publish(new PointerClickedEvent(mousepos.Value));
        }

        GridPosition? GetMousePosition()
        {
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            RaycastHit hit;
            
            if (Physics.Raycast(ray, out hit, Mathf.Infinity))
            {
                var cellView = hit.collider.gameObject.GetComponent<CellView>();
            
                return new GridPosition(cellView.X, cellView.Y);
            }

            return null;
        }
        

        // private GridPosition? WorldToCell(Vector3 worldPos)
        // {
        //     int x = Mathf.FloorToInt(worldPos.x / _cellSize);
        //     int y = Mathf.FloorToInt(worldPos.y / _cellSize);
        //
        //     if (x >= 0 && x < GridRules.Width && y >= 0 && y < GridRules.Height)
        //         return new GridPosition(x, y);
        //
        //     return null;
        // }

        private GridPosition WorldToCell(Vector2 screenPos)
        {
            // Пример: 16 пикселей = 1 клетка
            int x = Mathf.FloorToInt(screenPos.x / 16f);
            int y = Mathf.FloorToInt(screenPos.y / 16f);
            return new GridPosition(x, y);
        }
        
        private GridPosition ScreenPointToCell(Vector2 screenPos)
        {
            // Пример: 16 пикселей = 1 клетка
            int x = Mathf.FloorToInt(screenPos.x / 16f);
            int y = Mathf.FloorToInt(screenPos.y / 16f);
            return new GridPosition(x, y);
        }
    }
}