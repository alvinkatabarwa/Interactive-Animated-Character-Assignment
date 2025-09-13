using UnityEngine;

public class CharacterManager : MonoBehaviour
{
    private MyCharacterController[] characters;
    private int currentIndex = 0;

    [SerializeField] private KeyCode switchKey = KeyCode.Tab;

    private void Start()
    {
        characters = new MyCharacterController[]
        {
            GameObject.Find("Paladin J Nordstrom").GetComponent<MyCharacterController>(),
            GameObject.Find("Peasant Girl").GetComponent<MyCharacterController>(),
            GameObject.Find("Uriel A Plotexia").GetComponent<MyCharacterController>()
        };

        // Deactivate all first, then activate the starting one
        for (int i = 0; i < characters.Length; i++)
        {
            characters[i].SetActiveControl(false);
        }

        ActivateCharacter(currentIndex);
    }

    private void Update()
    {
        if (Input.GetKeyDown(switchKey))
        {
            characters[currentIndex].SetActiveControl(false);

            currentIndex = (currentIndex + 1) % characters.Length;

            ActivateCharacter(currentIndex);
        }
    }

    private void ActivateCharacter(int index)
    {
        characters[index].SetActiveControl(true);
        Debug.Log("Switched to: " + characters[index].name);
    }
}
