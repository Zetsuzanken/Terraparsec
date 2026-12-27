using System.Collections;
using TMPro;
using UnityEngine;

public class UIClock : MonoBehaviour
{
    public static UIClock Instance;

    public TextMeshProUGUI timerText;
    public TextMeshProUGUI penaltyText;
    public PanelFader penaltyFader;

    private int shownSeconds = -1;
    private Coroutine penaltyRoutine;

    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    private void Start()
    {
        if (PlayerResources.Instance != null)
        {
            PlayerResources.Instance.OnTimeUpdated += UpdateTimerDisplay;
            UpdateTimerDisplay(PlayerResources.Instance.remainingTime);
        }
    }

    private void OnDestroy()
    {
        if (PlayerResources.Instance != null)
        {
            PlayerResources.Instance.OnTimeUpdated -= UpdateTimerDisplay;
        }
    }

    private void UpdateTimerDisplay(float timeRemaining)
    {
        int totalSeconds = Mathf.FloorToInt(timeRemaining);
        if (totalSeconds == shownSeconds)
        {
            return;
        }

        shownSeconds = totalSeconds;
        timerText.text = $"{totalSeconds / 60:00}:{totalSeconds % 60:00}";
    }

    public void ShowPenaltyText(float secondsLost)
    {
        penaltyText.text = $"-{secondsLost} Sec";
        if (penaltyRoutine != null)
        {
            StopCoroutine(penaltyRoutine);
        }

        penaltyRoutine = StartCoroutine(ShowPenaltyEffect());
    }

    private IEnumerator ShowPenaltyEffect()
    {
        penaltyFader.FadeIn();
        yield return new WaitForSecondsRealtime(1.5f);
        penaltyFader.FadeOut();
    }
}
