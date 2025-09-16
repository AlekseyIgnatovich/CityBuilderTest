using System.ComponentModel.DataAnnotations;
using Application.Events;
using Application.Services;
using UnityEngine;
using Domain.Rules;
using MessagePipe;
using VContainer;
using VContainer.Unity;

namespace Presentation.Views
{
    public class GridView : MonoBehaviour, IStartable
    {
        [SerializeField, Required] private GameObject _cellPrefab;
        [SerializeField] private float _cellSize = 1f;

        private Transform _gridContainer;
        private CellView[,] _cells;

        private CellView _hoveredCell;
        private SpriteRenderer _highlightRenderer;
        
        [Inject] private ISubscriber<PointerHoverEvent> _pointerHoverSub;
        [Inject] private OccupiedCellsService _occupiedCells;
        
        private void Awake()
        {
            CreateGrid();
        }

        public void Start()
        {
            if (_pointerHoverSub != null)
            {
                _pointerHoverSub.Subscribe(OnHoveredCell);
            }
            else
            {
                Debug.LogError("Null pointer hover subscription");
            }
        }

        private void OnHoveredCell(PointerHoverEvent e)
        {
            if (_hoveredCell != null)
            {
                _hoveredCell.DefaultColor();
            }

            _hoveredCell = _cells[e.GridPosition.Value.X, e.GridPosition.Value.Y];
            if (_occupiedCells.OccupiedCells.Contains(e.GridPosition.Value))
            {
                _hoveredCell.InvalidColor();
            }
            else
            {
                _hoveredCell.Highlight();
            }
        }

        /// <summary>
        /// Создаёт визуальную сетку из спрайтов.
        /// </summary>
        private void CreateGrid()
        {
            _gridContainer = new GameObject("GridContainer").transform;
            _gridContainer.SetParent(transform);
            _gridContainer.localPosition = Vector3.zero;

            _cells = new CellView[GridRules.Width, GridRules.Height];

            for (int x = 0; x < GridRules.Width; x++)
            {
                for (int y = 0; y < GridRules.Height; y++)
                {
                    
                    GameObject cell = Instantiate(_cellPrefab, _gridContainer);
                    cell.transform.localPosition = new Vector3(x * _cellSize, y * _cellSize, 0);
                    _cells[x,y] = cell.GetComponent<CellView>();
                    _cells[x,y].Init(x, y);
                }
            }
        }

        private void OnDestroy()
        {
            Destroy(_gridContainer.gameObject);
        }
    }
}