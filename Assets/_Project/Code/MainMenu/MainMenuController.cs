using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenuController : MonoBehaviour
{
    public GameObject[] backgroundTiles;
    public float tileWidth = 19.2f;
    public float buffer = 19.2f;

    public float scrollSpeed = 2f;

    private Camera mainCam;

    private void Start()
    {
        mainCam = Camera.main;
    }

    private void Update()
    {
        if (mainCam != null)
        {
            mainCam.transform.position -= new Vector3(scrollSpeed * Time.deltaTime, 0f, 0f);
            BackgroundTiler.Reposition(backgroundTiles, mainCam.transform.position, tileWidth, buffer);
        }
    }

    public void OnPlayButton()
    {
        SceneManager.LoadScene("Gameplay");
    }

    public void OnExitButton()
    {
        Application.Quit();
    }
}
