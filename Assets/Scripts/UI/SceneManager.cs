using UnityEngine;
using UnityEngine.UI;
using UnitySceneManager = UnityEngine.SceneManagement.SceneManager;

namespace UI
{
    public class SceneManager : MonoBehaviour
    {
        private const string SoundMutedKey = "SoundMuted";

        [SerializeField] private string gameScene = "Tilemap";
        [SerializeField] private Image soundButtonImage;
        [SerializeField] private Sprite soundSprite;
        [SerializeField] private Sprite muteSprite;

        private void Awake()
        {
            AudioListener.pause = PlayerPrefs.GetInt(SoundMutedKey, 0) == 1;
            UpdateSoundIcon();
        }

        public void OnSoundClicked()
        {
            AudioListener.pause = !AudioListener.pause;
            UpdateSoundIcon();
            PlayerPrefs.SetInt(SoundMutedKey, AudioListener.pause ? 1 : 0);
            PlayerPrefs.Save();
        }

        private void UpdateSoundIcon()
        {
            if (soundButtonImage != null)
                soundButtonImage.sprite = AudioListener.pause ? muteSprite : soundSprite;
        }

        public void OnStartClicked()
        {
            UnitySceneManager.LoadScene(gameScene);
        }

        public void OnQuitClicked()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }
    }
}
