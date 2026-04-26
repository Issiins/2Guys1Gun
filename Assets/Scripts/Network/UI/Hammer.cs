using Game;
using UnityEngine;

namespace Network.UI
{
    public class Hammer : MonoBehaviour
    {
        public void OnClick() => NetworkManagerUtils.StopAndLoadScene("LevelEditorMenu");
    }
}