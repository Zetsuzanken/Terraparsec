using System.Collections;
using UnityEngine;

public partial class UIManager
{
    public void FadeOverlayIn()
    {
        if (fadeOverlayFader.TryGetComponent<CanvasGroup>(out CanvasGroup canvasGroup))
        {
            canvasGroup.blocksRaycasts = true;
        }
        fadeOverlayFader.FadeIn();
    }

    public void FadeOverlayOut()
    {
        fadeOverlayFader.FadeOut();
        _ = StartCoroutine(ResetRaycastBlock());
    }

    private IEnumerator ResetRaycastBlock()
    {
        yield return new WaitForSecondsRealtime(FadeOverlayDuration);

        if (fadeOverlayFader.TryGetComponent<CanvasGroup>(out CanvasGroup canvasGroup))
        {
            canvasGroup.blocksRaycasts = false;
        }
    }

    public void ShowWarningPanel(Transform closestObject)
    {
        lastClosestObject = closestObject;
        GameState.Block(PanelHold);

        string objectName = closestObject.name;
        if (closestObject.TryGetComponent<ObjectClickHandler>(out ObjectClickHandler oh) && oh.objectData is ICelestialObject co)
        {
            objectName = co.Name;
        }

        warningText.text = $"You've traveled too far. Return to {objectName} or warp elsewhere.";
        warningPanelFader.FadeIn();
    }

    public void CloseWarningPanel()
    {
        if (warningPanelFader.GetAlpha() > 0)
        {
            warningPanelFader.FadeOut();
        }

        GameState.Release(PanelHold);
    }

    public void ReturnToClosestObject()
    {
        if (lastClosestObject != null && spaceship != null)
        {
            // Hold the game still until the ship has been moved back.
            GameState.Block("return");
            FadeOverlayIn();
            CloseAllPanels();
            _ = StartCoroutine(ReturnSequence());
        }
    }

    private IEnumerator ReturnSequence()
    {
        yield return new WaitForSecondsRealtime(FadeOverlayDuration);

        if (lastClosestObject != null && spaceship != null)
        {
            MoveSpaceship(new Vector3(lastClosestObject.position.x, spaceship.position.y, spaceship.position.z));
        }
        FadeOverlayOut();
        GameState.Release("return");
    }

    public void MoveSpaceship(Vector3 position)
    {
        if (spaceship.TryGetComponent(out SpaceshipController controller))
        {
            controller.Teleport(position);
        }

        if (mainCamera.TryGetComponent(out CameraFollow cameraFollow))
        {
            cameraFollow.SnapToTarget();
        }
    }
}
