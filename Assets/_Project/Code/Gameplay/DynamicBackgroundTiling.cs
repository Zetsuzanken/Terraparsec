using UnityEngine;

public class DynamicBackgroundTiling : MonoBehaviour
{
    public GameObject[] backgroundTiles;
    public float tileWidth = 19.2f;
    public float buffer = 19.2f;

    private Camera mainCamera;

    private void Start()
    {
        mainCamera = Camera.main;
    }

    private void LateUpdate()
    {
        BackgroundTiler.Reposition(backgroundTiles, mainCamera.transform.position, tileWidth, buffer);
    }
}
