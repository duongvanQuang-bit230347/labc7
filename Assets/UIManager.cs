using UnityEngine;

public class UIManager : MonoBehaviour
{
    public GameObject optionsPanel;

    public void StartGame()
    {
        Debug.Log("Start Game");
    }

    public void OpenOptions()
    {
        Debug.Log("Open Options");
        optionsPanel.SetActive(true);
    }

    public void CloseOptions()
    {
        optionsPanel.SetActive(false);
    }

    public void ExitGame()
    {
        Debug.Log("Exit Game");
        Application.Quit();
    }
}