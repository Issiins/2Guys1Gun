using UnityEngine;
namespace PlayerScripts.HUD
{
    public class HUDManager : MonoBehaviour
    {
        public static HUDManager Instance;
        public PlayerHUD leftHUD;
        public PlayerHUD rightHUD;
        private void Awake() => Instance = this;
        public PlayerHUD GetHUDByPosition(float xPos)
        {
            return xPos < 0 ? leftHUD : rightHUD;
        }
    }
}