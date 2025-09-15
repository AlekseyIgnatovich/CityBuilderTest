/*using UnityEngine;
using UnityEngine.UIElements;
using Domain.Models;
using Unity.VisualScripting;

namespace Presentation.Views
{
    public class BuildingGhostView : MonoBehaviour
    {
        private VisualElement _ghost;
        private BuildingType _type;
        private readonly GridView _gridView;

        public BuildingGhostView(GridView gridView)
        {
            _gridView = gridView;
        }

        public void Initialize(VisualElement root)
        {
            _ghost = new VisualElement();
            _ghost.style.position = Position.Absolute;
            _ghost.style.width = 16;
            _ghost.style.height = 16;
            //_ghost.style.backgroundColor = Color.yellow.WithAlpha(0.5f);
            root.Add(_ghost);
        }

        public void SetType(BuildingType type)
        {
            _type = type;
            UpdatePosition();
        }

        public void UpdatePosition()
        {
            var pos = _gridView.GetHoveredCell();
            if (pos.HasValue)
            {
                _ghost.style.left = pos.Value.X * 16;
                _ghost.style.top = pos.Value.Y * 16;
            }
        }
    }
}*/