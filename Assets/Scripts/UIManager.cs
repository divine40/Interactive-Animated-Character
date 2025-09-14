using UnityEngine;

public class UIManager : MonoBehaviour
{
    public GameObject[] pages;
    private int currentPage = 0;

    void Start()
    {
        ShowPage(currentPage);
    }

    public void ShowPage(int index)
    {
        for (int i = 0; i < pages.Length; i++)
            pages[i].SetActive(i == index);
    }

    public void NextPage()
    {
        currentPage = (currentPage + 1) % pages.Length;
        ShowPage(currentPage);
    }

    public void PrevPage()
    {
        currentPage = (currentPage - 1 + pages.Length) % pages.Length;
        ShowPage(currentPage);
    }
}
