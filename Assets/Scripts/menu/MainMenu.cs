
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainMenu : MonoBehaviour
{
    private int selectedCharacter = 1;

    public void SelectCharacter1()
    {
        selectedCharacter = 1;
        Debug.Log("Menu: Personagem 1 selecionado!");
    }

    public void SelectCharacter2()
    {

        selectedCharacter = 2;
        Debug.Log("Personagem 2 selecionado!");
    }

    public void StartGame()
    {
        PlayerPrefs.SetInt("SelectedCharacter", selectedCharacter);
        PlayerPrefs.Save();

        SceneManager.LoadScene("Game");
    }
}