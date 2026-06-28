using UnityEngine;
using System.Collections.Generic;

public class MenuManager : MonoBehaviour
{
    // A history stack to track active UI panels
    private Stack<GameObject> menuHistory = new Stack<GameObject>();
    public GameObject currentMenu;

    void Start()
    {
        // Add the initial opening menu panel to history
        if (currentMenu != null)
        {
            menuHistory.Push(currentMenu);
        }
    }

    void Update()
    {
        // Listen for hardware Escape / Android Back button
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            GoBack();
        }
    }

    // Call this function when moving to a deeper sub-menu
    public void OpenNewMenu(GameObject newMenu)
    {
        if (currentMenu != null)
        {
            currentMenu.SetActive(false);
        }

        currentMenu = newMenu;
        currentMenu.SetActive(true);
        menuHistory.Push(currentMenu); // Track the panel
    }

    // Link this function to your UI Back Button
    public void GoBack()
    {
        // Ensure there is a menu to fall back on
        if (menuHistory.Count > 1)
        {
            menuHistory.Pop().SetActive(false); // Remove current menu
            currentMenu = menuHistory.Peek();   // Peek at previous menu
            currentMenu.SetActive(true);        // Re-enable it
        }
        else
        {
            Debug.Log("Already at the home/main menu.");
        }
    }
}
