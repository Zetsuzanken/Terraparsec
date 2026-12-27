using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ScorePanelController : MonoBehaviour
{
    public PanelFader scorePanelFader;
    public TextMeshProUGUI scoreValuesText;
    public TextMeshProUGUI scoreTotalText;

    public float descriptorDelay = 0.5f;
    public float letterDelay = 0.03f;

    public Button restartButton;
    public Button mainMenuButton;

    private void Start()
    {
        restartButton.onClick.RemoveAllListeners();
        restartButton.onClick.AddListener(() => UIManager.Instance.RestartGame());

        mainMenuButton.onClick.RemoveAllListeners();
        mainMenuButton.onClick.AddListener(() => UIManager.Instance.GoToMainMenu());
    }

    public void ShowScorePanel(Planet chosenPlanet, int finalscore)
    {
        _ = StartCoroutine(ShowScoreRoutine(chosenPlanet, finalscore));
    }

    private IEnumerator ShowScoreRoutine(Planet p, int f)
    {
        UIManager.Instance.FadeOverlayIn();
        yield return new WaitForSecondsRealtime(UIManager.Instance.FadeOverlayDuration);

        scorePanelFader.FadeIn();
        yield return new WaitForSecondsRealtime(scorePanelFader.fadeDuration);

        scoreValuesText.text = "";
        PlanetScoreCalculator.Result result = PlanetScoreCalculator.ScorePlanet(p, f);
        string[] paramDescriptors = GetParameterDescriptors(result);

        foreach (string desc in paramDescriptors)
        {
            scoreValuesText.text += desc + "\n";
            yield return new WaitForSecondsRealtime(descriptorDelay);
        }

        yield return StartCoroutine(TypeLetters($"TOTAL: {result.Total}", scoreTotalText));
    }

    private string[] GetParameterDescriptors(PlanetScoreCalculator.Result result)
    {
        int minutes = Mathf.FloorToInt(PlayerResources.Instance.remainingTime / 60);
        int seconds = Mathf.FloorToInt(PlayerResources.Instance.remainingTime % 60);

        string[] lines = new string[result.Parameters.Length + 1];
        for (int i = 0; i < result.Parameters.Length; i++)
        {
            lines[i] = TierToDescriptor(result.Parameters[i]);
        }

        lines[^1] = $"{minutes:00}:{seconds:00}";

        return lines;
    }

    private string TierToDescriptor(int tierPoints)
    {
        return tierPoints switch
        {
            100 => "Habitable",
            75 => "Likely habitable",
            50 => "Possibly habitable",
            25 => "Probably uninhabitable",
            _ => "Uninhabitable",
        };
    }

    private IEnumerator TypeLetters(string fullText, TextMeshProUGUI targetText)
    {
        targetText.text = "";
        foreach (char c in fullText)
        {
            targetText.text += c;
            yield return new WaitForSecondsRealtime(letterDelay);
        }
    }
}
