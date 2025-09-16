using UnityEngine;
using UnityEngine.UIElements;
using Application.Events;
using Cysharp.Threading.Tasks;
using MessagePipe;
using R3;
using VContainer;
using VContainer.Unity;

namespace Presentation.Views
{
    public class HudView : MonoBehaviour
    {
        private Label _goldLabel;
        private Button _saveBtn;
        private Button _loadBtn;
        [SerializeField] private UIDocument _root;

        [Inject] private readonly ISubscriber<GoldUpdatedEvent> _subscriber;
        [Inject] private readonly IPublisher<SaveCalledEvent> _savePublisher;
        [Inject] private readonly IPublisher<LoadCalledEvent> _loadPublisher;

        
        /*private void OnEnable()
        {
            // Получаем корневой элемент
            var container = _root.rootVisualElement.Q<VisualElement>(); // первый <ui:VisualElement>

            if (container == null)
            {
                Debug.LogError("HudView: не найден корневой VisualElement в UXML");
                return;
            }

            // Находим элементы по имени
            _saveBtn = container.Q<Button>("save-btn");
            _loadBtn = container.Q<Button>("load-btn");
            _goldLabel = container.Q<Label>("gold-label");

            // Подписываемся на события ТОЛЬКО после того как элементы найдены
            //if (_saveBtn != null)
            {
                _saveBtn.clicked += () =>
                {
                    Debug.LogError("SaveCalledEvent");
                };
                _saveBtn.clicked += () =>
                {
                    Debug.LogError("LoadCalledEvent");
                };
                // Альтернативные варианты (работают аналогично):
                // _saveBtn.RegisterCallback<ClickEvent>(OnSaveClickedWithEvent);
                // _saveBtn.clickable.clicked += OnSaveClicked;
            }
        
            //if (_loadBtn != null)
            {
                _loadBtn.clicked += () => { Debug.LogError("SaveCalledEvent"); };
                
            }
            
            _saveBtn.RegisterCallback<ClickEvent>((e) =>
            {
                Debug.LogError("LoadCalledEvent");
            });
            _loadBtn.RegisterCallback<ClickEvent>((e) =>
            {
                Debug.LogError("LoadCalledEvent");
            });
        }*/
        
        public void Start()
        {
            // Найти корневой VisualElement (он один, без имени, но с нужным layout)
            var container = _root.rootVisualElement.Q<VisualElement>(); // первый <ui:VisualElement>

            if (container == null)
            {
                Debug.LogError("HudView: не найден корневой VisualElement в UXML");
                return;
            }

            // Найти элементы по name
            _goldLabel = container.Q<Label>("gold-label");
            _saveBtn = container.Q<Button>("save-btn");
            _loadBtn = container.Q<Button>("load-btn");

            // if (_goldLabel == null) Debug.LogError("Не найден gold-label");
            // if (_saveBtn == null) Debug.LogError("Не найден save-btn");
            // if (_loadBtn == null) Debug.LogError("Не найден load-btn");

            _saveBtn.clicked += () =>
            {
                Debug.LogError("SaveCalledEvent");
                _savePublisher.Publish(new SaveCalledEvent());
            }; 
          
            _loadBtn.clicked += () =>
            {
                Debug.LogError("LoadCalledEvent");
                _loadPublisher.Publish(new LoadCalledEvent());
            };
            
            
            _subscriber.Subscribe(e => UpdateGold(e.NewAmount));
        }

        public void UpdateGold(int newAmount)
        {
            _goldLabel.text = $"Gold: {newAmount}";
        }
    }
}