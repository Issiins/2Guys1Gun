using Mirror;
using PlayerScripts;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace Game
{
    public class PauseScreen : MonoBehaviour, IVoteScreen
    {
        [SerializeField] private Button voteRestartButton;
        [SerializeField] private Button backToLobbyButton;
        [SerializeField] private Button backToGameButton;
        [SerializeField] private Image numberOfVotesImage;
        [SerializeField] private Sprite[] numberSprites;
        [SerializeField] private GameObject countdownPanel;
        [SerializeField] private Image countdownImage;
        [SerializeField] private GameObject votePanel;
        public static PauseScreen Instance;
        private void Awake()
        {
            Instance = this;
            gameObject.SetActive(false);
        }
        public void Show()
        {
            gameObject.SetActive(true);
            GetLocalInputHandler()?.DisableInput();
            votePanel.SetActive(true);
            countdownPanel.SetActive(false);
            backToGameButton.gameObject.SetActive(true);
            voteRestartButton.interactable = true;
            numberOfVotesImage.sprite = numberSprites[0];
        }
        public void Hide()
        {
            gameObject.SetActive(false);
            GetLocalInputHandler()?.EnableInput();
        }
        public void Show(string message) { }
        public bool IsVisible => gameObject.activeSelf;
        public void ShowCountdown(int startValue)
        {
            countdownPanel.SetActive(true);
            votePanel.SetActive(false);
            backToGameButton.gameObject.SetActive(false);
            countdownImage.sprite = numberSprites[startValue];
        }
        public void UpdateVoteCount(int count)
        {
            if (count >= 0 && count < numberSprites.Length)
                numberOfVotesImage.sprite = numberSprites[count];
        }
        public void UpdateCountdown(int value)
        {
            if (value <= 0 || value >= numberSprites.Length) return;
            countdownPanel.SetActive(true);
            votePanel.SetActive(false);
            countdownImage.sprite = numberSprites[value];
        }
        private InputHandler GetLocalInputHandler() => NetworkClient.localPlayer?.GetComponentInChildren<InputHandler>();
        public void OnUnpauseClicked() => DeathScreenManager.Instance?.OnUnpauseClicked();
        public void OnVoteRestartClicked() => DeathScreenManager.Instance?.OnVoteRestartClicked();
        public void OnBackToLobbyClicked() => DeathScreenManager.Instance?.OnBackToLobbyClicked();
    }
}