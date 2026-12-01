using Player.Party;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace UI
{
    public class GameOverUI : MonoBehaviour
    {
        [SerializeField] private GameObject panel;
        [SerializeField] private CanvasGroup panelGroup;
        [SerializeField] private float showDelay = 1f;
        [SerializeField] private float fadeDuration = 0.5f;

        private bool isShown;

        private void OnEnable() => PartyManager.OnPartyWiped += HandlePartyWiped;
        private void OnDisable() => PartyManager.OnPartyWiped -= HandlePartyWiped;

        private void Start() => panel.SetActive(false);

        private void HandlePartyWiped()
        {
            if (isShown) return;
            isShown = true;
            StartCoroutine(ShowRoutine());
        }

        private IEnumerator ShowRoutine()
        {
            yield return new WaitForSeconds(showDelay);

            panel.SetActive(true);
            panelGroup.alpha = 0f;

            Time.timeScale = 0f;
            for (float t = 0f; t < fadeDuration; t += Time.unscaledDeltaTime)
            {
                panelGroup.alpha = Mathf.Lerp(0f, 1f, t / fadeDuration);
                yield return null;
            }
            panelGroup.alpha = 1f;
        }

        public void Retry()
        {
            Time.timeScale = 1f;
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }

        public void Quit()
        {
            Time.timeScale = 1f;
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }
    }
}
