using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using DG.Tweening;
using ChaseGame.Infrastructure;
using ChaseGame.Menu;

public class LoadingBar : MonoBehaviour
{
    [Header("Loading Progress")]
    [SerializeField] private GameObject loadingBarRoot;
    [SerializeField] private Image loadingFill;
    [SerializeField] private float loadingTime = 3f;

    [Header("Animated Elements")]
    [SerializeField] private RectTransform logoTransform;
    [SerializeField] private Button startButton;
    [SerializeField] private RectTransform startPromptTransform;

    [Header("Settings Overlay")]
    [SerializeField] private Button settingsButton;
    [SerializeField] private SettingsPanelView settingsPanel;

    private AsyncOperation asyncOperation;
    private bool readyToStart;
    private bool started;

    private void Awake()
    {
        if (startButton != null)
        {
            startButton.onClick.AddListener(OnStartClicked);
            startButton.gameObject.SetActive(false);
        }

        if (settingsButton != null && settingsPanel != null)
        {
            settingsButton.onClick.AddListener(() => settingsPanel.Open());
        }

        if (settingsPanel != null)
        {
            settingsPanel.gameObject.SetActive(false);
        }
    }

    private void Start()
    {
        Time.timeScale = 1f;
        StartLogoPulse();
        StartCoroutine(LoadSceneAsync());
    }

    private void OnDestroy()
    {
        if (logoTransform != null) logoTransform.DOKill();
        if (startPromptTransform != null) startPromptTransform.DOKill();
        if (loadingFill != null) loadingFill.DOKill();
    }

    private void StartLogoPulse()
    {
        if (logoTransform == null) return;
        logoTransform.localScale = Vector3.one;
        logoTransform
            .DOScale(1.06f, 0.9f)
            .SetEase(Ease.InOutSine)
            .SetLoops(-1, LoopType.Yoyo)
            .SetUpdate(true);
    }

    private IEnumerator LoadSceneAsync()
    {
        yield return null;

        asyncOperation = SceneManager.LoadSceneAsync(SceneNames.Menu);
        if (asyncOperation != null)
        {
            asyncOperation.allowSceneActivation = false;
        }

        if (loadingFill != null)
        {
            loadingFill.fillAmount = 0f;
            loadingFill
                .DOFillAmount(1f, loadingTime)
                .SetEase(Ease.Linear)
                .SetUpdate(true)
                .OnComplete(ShowStartPrompt);
        }
        else
        {
            yield return new WaitForSecondsRealtime(loadingTime);
            ShowStartPrompt();
        }
    }

    private void ShowStartPrompt()
    {
        readyToStart = true;
        AudioManager.StartMusic();

        if (loadingBarRoot != null)
        {
            loadingBarRoot.SetActive(false);
        }

        if (startButton != null)
        {
            startButton.gameObject.SetActive(true);
            RectTransform target = startPromptTransform != null
                ? startPromptTransform
                : startButton.GetComponent<RectTransform>();
            if (target != null)
            {
                target.DOKill();
                target.localScale = Vector3.one;
                target
                    .DOScale(1.1f, 0.65f)
                    .SetEase(Ease.InOutSine)
                    .SetLoops(-1, LoopType.Yoyo)
                    .SetUpdate(true);
            }
        }
        else
        {
            OnStartClicked();
        }
    }

    private void OnStartClicked()
    {
        if (!readyToStart || started) return;
        started = true;

        if (asyncOperation != null)
        {
            asyncOperation.allowSceneActivation = true;
        }
        else
        {
            SceneManager.LoadScene(SceneNames.Menu);
        }
    }
}
