using UnityEngine;
using UnityEngine.UIElements;
using Application.Events;
using Cysharp.Threading.Tasks;
using MessagePipe;
using R3;

namespace Presentation.Views
{
    /// <summary>
    /// Отображение HUD: золото, кнопки сохранения/загрузки.
    /// </summary>
    public class HudView : MonoBehaviour
    {
        private Label _goldLabel;
        private Button _saveBtn;
        private Button _loadBtn;
        [SerializeField] private UIDocument _root;

        private readonly ISubscriber<GoldUpdatedEvent> _subscriber;
        private readonly IPublisher<SaveCompletedEvent> _savePublisher;
        private readonly IPublisher<LoadCompletedEvent> _loadPublisher;

        public HudView(
            ISubscriber<GoldUpdatedEvent> subscriber,
            IPublisher<SaveCompletedEvent> savePublisher,
            IPublisher<LoadCompletedEvent> loadPublisher)
        {
            _subscriber = subscriber;
            _savePublisher = savePublisher;
            _loadPublisher = loadPublisher;
        }

        public void Initialize()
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

            // ✅ Правильно: используем инжектированные паблишеры
            _saveBtn.clicked += () => _savePublisher.Publish(new SaveCompletedEvent());
            _loadBtn.clicked += () => _loadPublisher.Publish(new LoadCompletedEvent());

            // Подписываемся на изменения золота
            //_subscriber.Subscribe(e => UpdateGold(e.NewAmount)).AddTo(this);
            _subscriber.Subscribe(e => UpdateGold(e.NewAmount));
        }

        /// <summary>
        /// Обновляет отображение золота.
        /// </summary>
        /// <param name="newAmount">Новое количество золота.</param>
        public void UpdateGold(int newAmount)
        {
            _goldLabel.text = $"Gold: {newAmount}";
        }
    }
}