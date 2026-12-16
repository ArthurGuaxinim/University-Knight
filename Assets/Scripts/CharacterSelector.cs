
using UnityEngine;

public class CharacterSelector : MonoBehaviour
{
    [Header("Personagens")]
    [SerializeField] private GameObject character1;
    [SerializeField] private GameObject character2;

    private void Awake()
    {
        int selectedCharacter = PlayerPrefs.GetInt("SelectedCharacter", 1);

        character1.SetActive(selectedCharacter == 1);
        character2.SetActive(selectedCharacter == 2);

        GetComponent<PlayerMovement>().UpdateAnimator();
    }
}