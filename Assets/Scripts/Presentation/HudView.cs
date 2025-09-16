using UnityEngine;
using UnityEngine.UIElements;
using Application.Events;
using MessagePipe;
using VContainer;

namespace Presentation.Views
{
    public class HudView : MonoBehaviour
    {
        [SerializeField] private UIDocument _root;

        [Inject] private readonly ISubscriber<GoldUpdatedEvent> _subscriber;
        [Inject] private readonly IPublisher<SaveCalledEvent> _savePublisher;
        [Inject] private readonly IPublisher<LoadCalledEvent> _loadPublisher;
        
        private Label _goldLabel;
        private Button _saveBtn;
        private Button _loadBtn;

        public void Start()
        {
            var container = _root.rootVisualElement.Q<VisualElement>(); // первый <ui:VisualElement>
            if (container == null)
            {
                Debug.LogError("HudView: не найден корневой VisualElement в UXML");
                return;
            }

            _goldLabel = container.Q<Label>("gold-label");
            _saveBtn = container.Q<Button>("save-btn");
            _loadBtn = container.Q<Button>("load-btn");

            _saveBtn.clicked += () =>
            {
                _savePublisher.Publish(new SaveCalledEvent());
            }; 
          
            _loadBtn.clicked += () =>
            {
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