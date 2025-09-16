using Domain.Models;
using UnityEngine;
using UnityEngine.UIElements;

namespace Presentation.Views
{
    public class BuildingInfoPanelView : MonoBehaviour
    {
        private VisualElement _panel;
        private Label _levelLabel;
        private Button _upgradeBtn, _moveBtn, _deleteBtn;
        [SerializeField] private UIDocument _root;

        public void Initialize()
        {
            _panel = _root.rootVisualElement.Q<VisualElement>("building-info");
            _levelLabel = _panel.Q<Label>("level");
            _upgradeBtn = _panel.Q<Button>("upgrade");
            _moveBtn = _panel.Q<Button>("move");
            _deleteBtn = _panel.Q<Button>("delete");

            Hide();
        }

        public void Show(BuildingData data)
        {
            _panel.style.display = DisplayStyle.Flex;
            _levelLabel.text = $"Level: {data.Level}";

            // _upgradeBtn.clicked = () => MessageBroker<>.Default.Publish(new BuildingUpgradedEvent(data));
            // _moveBtn.clicked = () => MessageBroker.Default.Publish(new BuildingMovedRequestEvent(data)); // лучше событие
            // _deleteBtn.clicked = () => MessageBroker.Default.Publish(new BuildingRemovedEvent(data.Position));
        }

        public void Hide() => _panel.style.display = DisplayStyle.None;
    }
}