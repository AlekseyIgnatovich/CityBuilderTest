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
        private VisualElement _root;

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

        public void Initialize(VisualElement root)
        {
            _root = root;
            _goldLabel = root.Q<Label>("gold-label");
            _saveBtn = root.Q<Button>("save-btn");
            _loadBtn = root.Q<Button>("load-btn");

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