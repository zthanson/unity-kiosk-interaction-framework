using UnityEngine;

/// <summary>
/// Controls the high-level kiosk screen state and applies the correct UI visibility.
/// 
/// This first implementation directly toggles screen GameObjects.
/// As the project grows, this may be refactored into an event-driven screen system.
/// </summary>

public class KioskStateController : MonoBehaviour 
{
    private KioskState currentState = KioskState.Attract;

    [SerializeField] private GameObject attractScreen;
    [SerializeField] private GameObject mainMenuScreen;

    private void Start()
    {
        // Ensure the scene starts in the correct visual state.
        ApplyState();
    }

    /// <summary>
    /// Changes the kiosk to a new state and updates the visible screen.
    /// </summary>
    public void ChangeState(KioskState newState)
    {
        // Avoid reapplying the same state unnecessarily. 
        if(currentState == newState)
        {
            return;
        }

        currentState = newState;
        ApplyState();
    }

    /// <summary>
    /// Button-friendly method for returning to the attract screen.
    /// </summary>
    public void ShowAttractScreen()
    {
        ChangeState(KioskState.Attract);
    }

    /// <summary>
    /// Button-friendly method for showing the main menu.
    /// </summary>
    public void ShowMainMenu()
    {
        ChangeState(KioskState.MainMenu);
    }

    /// <summary>
    /// Applies the current state by enabling the matching screen
    /// and disabling screens that should not be visible.
    /// </summary>
    private void ApplyState()
    {
        switch (currentState)
        {
            case KioskState.Attract:
                attractScreen.SetActive(true);
                mainMenuScreen.SetActive(false);
                break;

            case KioskState.MainMenu:
                attractScreen.SetActive(false);
                mainMenuScreen.SetActive(true);
                break;

            case KioskState.Exhibit:
                attractScreen.SetActive(false);
                mainMenuScreen.SetActive(false);
                break;
        }
    }
}
