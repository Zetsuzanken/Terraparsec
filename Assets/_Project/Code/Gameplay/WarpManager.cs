using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WarpManager : MonoBehaviour
{
    public static WarpManager Instance;

    public Transform spaceship;

    private readonly List<Warpable> allWarpables = new();

    private Warpable earthWarpable;
    private Warpable currentDepartingObject = null;

    [HideInInspector]
    public bool hasLeftEarth = false;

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
        allWarpables.AddRange(FindObjectsByType<Warpable>());
        // The search returns no fixed order, so keep the warp menu consistent: by system, star first.
        allWarpables.Sort((a, b) =>
        {
            int bySystem = a.starSystemID.CompareTo(b.starSystemID);
            if (bySystem != 0)
            {
                return bySystem;
            }

            int starFirst = b.isStar.CompareTo(a.isStar);
            return starFirst != 0 ? starFirst : a.transform.position.x.CompareTo(b.transform.position.x);
        });
        GameObject earthObj = GameObject.FindGameObjectWithTag("Finish");

        if (earthObj != null && earthObj.TryGetComponent(out Warpable earthW))
        {
            earthWarpable = earthW;
        }
    }

    public void OpenWarpPanel(Warpable currentObject)
    {
        if (UIManager.Instance.IsInteracting)
        {
            return;
        }

        currentDepartingObject = currentObject;
        List<Warpable> validDestinations = GetValidWarpDestinations(currentObject);
        UIManager.Instance.OpenWarpPanel(validDestinations);
    }

    private List<Warpable> GetValidWarpDestinations(Warpable current)
    {
        List<Warpable> results = new();

        if (IsEarth(current))
        {
            foreach (Warpable w in allWarpables)
            {
                if (w == current)
                {
                    continue;
                }

                if (w.isStar)
                {
                    results.Add(w);
                }
            }
            return results;
        }

        if (current.isStar)
        {
            foreach (Warpable w in allWarpables)
            {
                if (w == current)
                {
                    continue;
                }

                if (w.starSystemID == current.starSystemID || w.isStar || IsEarth(w))
                {
                    results.Add(w);
                }
            }
        }
        else
        {
            foreach (Warpable w in allWarpables)
            {
                if (w != current && w.starSystemID == current.starSystemID)
                {
                    results.Add(w);
                }
            }
        }

        return results;
    }

    private bool IsEarth(Warpable w)
    {
        return w == earthWarpable;
    }

    public void WarpTo(Warpable dest)
    {
        _ = StartCoroutine(WarpSequence(dest));
    }

    private IEnumerator WarpSequence(Warpable dest)
    {
        UIManager.Instance.CloseAllPanels();
        bool departingEarthForTheFirstTime = !hasLeftEarth && currentDepartingObject != null && IsEarth(currentDepartingObject);

        if (departingEarthForTheFirstTime)
        {
            PlayerResources.Instance.UseEnergy(PlayerResources.Instance.warpEnergyCost);
            hasLeftEarth = true;
            PlayerResources.Instance.StartTimer();
        }
        else
        {
            PlayerResources.Instance.HandleWarp();
        }

        if (UIManager.Instance.gameHasEnded)
        {
            yield break;
        }

        GameState.Block("warp");
        SpriteHoverEffect.SetHoverEnabled(false);
        UIManager.Instance.FadeOverlayIn();

        yield return new WaitForSecondsRealtime(UIManager.Instance.FadeOverlayDuration);

        if (spaceship != null)
        {
            UIManager.Instance.MoveSpaceship(new Vector3(dest.warpPosition.x, dest.warpPosition.y - 2, spaceship.position.z));

            if (!dest.isStar)
            {
                dest.visited = true;
            }

            Transform newClosestObject = PlayerDistanceMonitor.Instance.FindClosestObject();
            PlayerDistanceMonitor.Instance.UpdateClosestObject(newClosestObject);
        }

        UIManager.Instance.FadeOverlayOut();
        SpriteHoverEffect.SetHoverEnabled(true);
        GameState.Release("warp");
        Input.ResetInputAxes();
        currentDepartingObject = null;
    }
}
