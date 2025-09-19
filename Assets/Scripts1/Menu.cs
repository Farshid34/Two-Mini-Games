using UnityEngine;

public class Menu : MonoBehaviour
{
    public GameObject MenuPanel;

    public void ToggleMenu()
    {
        if (Score.chances > 0 && Water_Drop.chances > 0)
        {
            if (MenuPanel.activeSelf)
            {
                Time.timeScale = 1;
                MenuPanel.SetActive(false);
                return;
            }
        }
        
        
            if (MenuPanel.activeSelf == false)
            {
                Time.timeScale = 0;
                MenuPanel.SetActive(true);
                
            }
        
        
    }
}
