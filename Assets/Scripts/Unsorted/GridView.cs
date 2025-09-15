using System.ComponentModel.DataAnnotations;
using Domain.Gameplay.Models;
using UnityEngine;
using UnityEngine.UIElements;
using Domain.Models;
using Domain.Rules;

namespace Presentation.Views
{
    public class GridView : MonoBehaviour
    {
        [SerializeField, Required] private Texture2D _gridTexture;
        private VisualElement _gridElement;
        private GridPosition? _hoveredCell;

        public void Initialize(VisualElement root)
        {
            _gridElement = root.Q<VisualElement>("grid");
            _gridElement.style.backgroundImage = new StyleBackground(_gridTexture);
            _gridElement.RegisterCallback<MouseMoveEvent>(OnMouseMove);
        }

        private void OnMouseMove(MouseMoveEvent evt)
        {
            var localPos = _gridElement.WorldToLocal(evt.mousePosition);
            var cellSize = 16f; // pixel size per cell
            var x = Mathf.FloorToInt(localPos.x / cellSize);
            var y = Mathf.FloorToInt(localPos.y / cellSize);

            if (x >= 0 && x < GridRules.Width && y >= 0 && y < GridRules.Height)
            {
                _hoveredCell = new GridPosition(x, y);
                UpdateHighlight();
            }
        }

        public GridPosition? GetHoveredCell() => _hoveredCell;

        private void UpdateHighlight()
        {
            // Можно отправить событие о ховере, чтобы Presenter решил цвет
        }
    }
}