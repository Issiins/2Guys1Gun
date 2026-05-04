using UnityEngine;
using UnityEngine.UI;
using TMPro;
namespace PlayerScripts.HUD
{
    public class PlayerHUD : MonoBehaviour
    {
        [SerializeField] private Slider hpSlider;
        [SerializeField] private TextMeshProUGUI ammoText;
        public void UpdateHealth(float current, float max) 
        {
            if (hpSlider == null) return;
            hpSlider.maxValue = max;
            hpSlider.value = current;
        }
        public void UpdateAmmo(int current, int max)
        {
            if (ammoText == null) return;
            ammoText.text = $"{current} / {max}";
        }

        public void SetAmmoVisible(bool visible)
        {
            if (ammoText == null) return;
            ammoText.enabled = visible;
        }

    }
}