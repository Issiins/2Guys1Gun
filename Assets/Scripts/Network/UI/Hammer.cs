using System.Collections;
using Game;
using UnityEngine;

namespace Network.UI
{
    public class Hammer : MonoBehaviour
    {
        public void OnClick()
        {
            StartCoroutine(OpenMenu());
        }
        private IEnumerator OpenMenu()
        {
            UIManager.ShowLoading("Loading level editor menu...");
            yield return new WaitForSeconds(0.2f); 
            NetworkManagerUtils.StopAndLoadScene("LevelEditorMenu");
        }
    }
}