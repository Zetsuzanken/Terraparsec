using UnityEngine;

public class StarGenerator : MonoBehaviour
{
    public SpriteClassifier spriteClassifier;

    private void Start()
    {
        foreach (ObjectClickHandler h in FindObjectsByType<ObjectClickHandler>())
        {
            if (h.objectData is Star starAsset)
            {
                // Work on a copy so playing never rewrites the asset.
                Star starData = Instantiate(starAsset);
                h.objectData = starData;
                starData.starName = "";
                starData.AssignRandomName();

                if (h.TryGetComponent(out Warpable warpable))
                {
                    warpable.UpdateWarpableNameFromObjectData();
                }

                spriteClassifier.AssignSprite(h.gameObject);
            }
        }
    }
}
