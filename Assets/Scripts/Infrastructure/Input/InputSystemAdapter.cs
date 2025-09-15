using UnityEngine;
using UnityEngine.InputSystem;
using Application.Events;
using Domain.Gameplay.Models;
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

        private InputActions _input;

        private void Awake()
        {
            _input = new InputActions();
            _input.UI.Click.performed += OnClick;
            _input.Enable();
        }

        private void OnClick(UnityEngine.InputSystem.InputAction.CallbackContext ctx)
        {
            var screenPos = Mouse.current.position.ReadValue();
            var gridPos = ScreenPointToCell(screenPos);
            _pointerPublisher.Publish(new PointerClickedEvent(gridPos));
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