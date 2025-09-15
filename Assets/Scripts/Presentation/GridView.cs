using System.ComponentModel.DataAnnotations;
using Application.Events;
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

        [SerializeField, Min(1)] private float _cellSize = 1f;

        private Transform _gridContainer;
        private CellView[,] _cells;

        private CellView _hoveredCell;
        private SpriteRenderer _highlightRenderer;
        
        [Inject] private ISubscriber<PointerHoverEvent> _pointerHoverSub;
        
        private void Awake()
        {
            CreateGrid();
        }

        public void Start()
        {
            if (_pointerHoverSub != null)
            {
                _pointerHoverSub.Subscribe(OnHoweredCell);
            }
            else
            {
                Debug.LogError("Null pointer hover subscription");
            }
        }

        private void OnHoweredCell(PointerHoverEvent e)
        {
//            Debug.LogError("OnPointerClicked");
            if (_hoveredCell != null)
            {
                _hoveredCell.DefaultColor();
            }
            
            _hoveredCell = _cells[e.Position.Value.X, e.Position.Value.Y];
            _hoveredCell.Highlight();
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