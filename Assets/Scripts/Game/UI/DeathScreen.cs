using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;
namespace Game
{
    public class DeathScreen : MonoBehaviour, IVoteScreen
    {
        [SerializeField] private Button voteRestartButton;
        [SerializeField] private Button backToLobbyButton;
        [SerializeField] private Image numberOfVotesImage;
        [SerializeField] private Sprite[] numberSprites;
        [SerializeField] private GameObject countdownPanel;
        [SerializeField] private Image countdownImage;
        [SerializeField] private GameObject votePanel;
        public static DeathScreen Instance;
        
        private void Awake()
        {
            Instance = this;
            gameObject.SetActive(false);
        }

        public void Show()
        {
            gameObject.SetActive(true);
            votePanel.SetActive(true);
            countdownPanel.SetActive(false);
            voteRestartButton.interactable = true;
            numberOfVotesImage.sprite = numberSprites[0];
        }

        public void Hide()
        {
            gameObject.SetActive(false);
        }
        public void Show(string message) { }
        public bool IsVisible => gameObject.activeSelf;

        public void ShowCountdown(int startValue)
        {
            countdownPanel.SetActive(true);
            votePanel.SetActive(false);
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

        public void OnVoteRestartClicked() => DeathScreenManager.Instance?.OnVoteRestartClicked();
        public void OnBackToLobbyClicked() => DeathScreenManager.Instance?.OnBackToLobbyClicked();
    }
}