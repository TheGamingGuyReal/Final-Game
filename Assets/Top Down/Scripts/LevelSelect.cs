using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class LevelSelect : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public TextMeshPro ExplainerText;
    
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Keyboard.current.digit1Key.isPressed)
        {
            ExplainerText.text = "Loading Level 1!";
            SceneManager.LoadScene("Level 1");
        }
        if (Keyboard.current.digit2Key.isPressed)
        {
            ExplainerText.text = "Loading Level 2!";
            SceneManager.LoadScene("Level 2");
        }
        if (Keyboard.current.digit3Key.isPressed)
        {
            ExplainerText.text = "Loading Level 3!";
            SceneManager.LoadScene("Level 3");
        }
        if (Keyboard.current.digit4Key.isPressed)
        {
            ExplainerText.text = "Loading Level 4!";
            SceneManager.LoadScene("Level 4");
        }
        if (Keyboard.current.digit5Key.isPressed)
        {
            ExplainerText.text = "Loading Level 5!";
            SceneManager.LoadScene("Level 5");
        }
        if (Keyboard.current.digit6Key.isPressed)
        {
            ExplainerText.text = "Loading Boss!"; 
            SceneManager.LoadScene("Boss Level");
        }
    }
}
