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
        [Inject] private readonly IPublisher<SaveCompletedEvent> _savePublisher;
        [Inject] private readonly IPublisher<LoadCompletedEvent> _loadPublisher;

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

            if (_goldLabel == null) Debug.LogError("Не найден gold-label");
            if (_saveBtn == null) Debug.LogError("Не найден save-btn");
            if (_loadBtn == null) Debug.LogError("Не найден load-btn");

            _saveBtn.clicked += () => _savePublisher.Publish(new SaveCompletedEvent());
            _loadBtn.clicked += () => _loadPublisher.Publish(new LoadCompletedEvent());

            // Подписываемся на изменения золота
            //_subscriber.Subscribe(e => UpdateGold(e.NewAmount)).AddTo(this);
            _subscriber.Subscribe(e => UpdateGold(e.NewAmount));
        }

        public void UpdateGold(int newAmount)
        {
            Debug.LogError($"-----UpdateGold--{newAmount}");
            
            _goldLabel.text = $"Gold: {newAmount}";
        }
    }
}