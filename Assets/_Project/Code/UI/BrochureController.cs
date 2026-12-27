using UnityEngine;
using UnityEngine.UI;

public class BrochureController : MonoBehaviour
{
    public GameObject brochurePanel;
    public PanelFader brochurePanelFader;
    public GameObject[] pages;

    public Button buttonPrevious;
    public Button buttonNext;
    public Button buttonClose;

    public Button openBrochureButton;

    private int currentPageIndex = 0;
    private bool isOpen = false;

    private void Start()
    {
        for (int i = 0; i < pages.Length; i++)
        {
            pages[i].SetActive(false);
        }

        if (buttonPrevious)
        {
            buttonPrevious.onClick.RemoveAllListeners();
            buttonPrevious.onClick.AddListener(OnPreviousClicked);
        }

        if (buttonNext)
        {
            buttonNext.onClick.RemoveAllListeners();
            buttonNext.onClick.AddListener(OnNextClicked);
        }

        if (buttonClose)
        {
            buttonClose.onClick.RemoveAllListeners();
            buttonClose.onClick.AddListener(CloseBrochure);
        }

        if (openBrochureButton)
        {
            openBrochureButton.onClick.RemoveAllListeners();
            openBrochureButton.onClick.AddListener(OpenBrochure);
        }
    }

    public void OpenBrochure()
    {
        if (isOpen)
        {
            return;
        }

        if (WarpManager.Instance.hasLeftEarth)
        {
            PlayerResources.Instance.DeductTime(5f);
        }

        isOpen = true;
        GameState.Block("brochure");

        ShowPage(currentPageIndex);

        brochurePanelFader.FadeIn();
    }

    public void CloseBrochure()
    {
        if (!isOpen)
        {
            return;
        }

        brochurePanelFader.FadeOut();

        isOpen = false;
        GameState.Release("brochure");
    }

    private void OnNextClicked()
    {
        if (currentPageIndex < pages.Length - 1)
        {
            pages[currentPageIndex].SetActive(false);
            currentPageIndex++;
            ShowPage(currentPageIndex);
        }
    }

    private void OnPreviousClicked()
    {
        if (currentPageIndex > 0)
        {
            pages[currentPageIndex].SetActive(false);
            currentPageIndex--;
            ShowPage(currentPageIndex);
        }
    }

    private void ShowPage(int index)
    {
        if (index < 0 || index >= pages.Length)
        {
            return;
        }

        for (int i = 0; i < pages.Length; i++)
        {
            pages[i].SetActive(false);
        }
        pages[index].SetActive(true);

        if (buttonPrevious != null)
        {
            buttonPrevious.interactable = index > 0;
        }

        if (buttonNext != null)
        {
            buttonNext.interactable = index < pages.Length - 1;
        }
    }
}
