using Mirror;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Network.UI
{
    public class Hammer : MonoBehaviour
    {
        public void OnClick()
        {
            Destroy(NetworkManager.singleton.gameObject);
            SceneManager.LoadScene("LevelEditorMenu");
        }
    }
}