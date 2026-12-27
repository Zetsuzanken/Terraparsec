using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public partial class UIManager
{
    private void EndJourney()
    {
        gameHasEnded = true;
        GameState.Block("end");
        PlayerResources.Instance.StopTimer();

        Planet chosen = PlanetMarker.Instance.chosenPlanet;
        int bonus = Mathf.FloorToInt(PlayerResources.Instance.remainingTime) / 10;

        ScorePanelController scoreCtrl = FindAnyObjectByType<ScorePanelController>();
        scoreCtrl.ShowScorePanel(chosen, bonus);
    }

    public void TriggerGameOver(string reason)
    {
        gameHasEnded = true;
        GameState.Block("end");

        _ = PlayerResources.Instance.SetTime(0f);
        PlayerResources.Instance.StopTimer();

        CloseAllPanels();
        FadeOverlayIn();
        _ = StartCoroutine(ShowEndGame(reason));
    }

    private IEnumerator ShowEndGame(string reason)
    {
        yield return new WaitForSecondsRealtime(FadeOverlayDuration);

        endGameText.text = reason;
        endGamePanelFader.FadeIn();
        GameState.Block(PanelHold);
    }

    public void RestartGame()
    {
        GameState.Reset();
        SceneManager.LoadScene("Gameplay");
    }

    public void GoToMainMenu()
    {
        GameState.Reset();
        SceneManager.LoadScene("MainMenu");
    }
}
