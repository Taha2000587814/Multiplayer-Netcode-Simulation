using UnityEngine;
using Unity.Netcode;
using UnityEngine.UI;

public class NetworkUIManager : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private GameObject uiPanel;   
    [SerializeField] private CanvasGroup canvasGroup; 

    [Header("Buttons")]
    [SerializeField] private Button hostButton;
    [SerializeField] private Button joinButton;

    private void Start()
    {
        hostButton.onClick.AddListener(HostGame);
        joinButton.onClick.AddListener(JoinGame);
    }

    private void HostGame()
    {
        if (NetworkManager.Singleton.StartHost())
        {
            FadeOutUI();
        }
    }

    private void JoinGame()
    {
        if (NetworkManager.Singleton.StartClient())
        {
            FadeOutUI();
        }
    }

    private void FadeOutUI()
    {
        
        StartCoroutine(FadeCanvas());
    }

    private System.Collections.IEnumerator FadeCanvas()
    {
        float duration = 0.5f;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            canvasGroup.alpha = Mathf.Lerp(1f, 0f, elapsed / duration);
            yield return null;
        }

        uiPanel.SetActive(false);
    }
}
