using UnityEngine;

// Listens for the ESC key (or the Android back button) and toggles the pause menu.
public class PauseInput : MonoBehaviour
{
    [SerializeField] private PauseMenu pauseMenu;

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            pauseMenu.TogglePause();
        }
    }
}
