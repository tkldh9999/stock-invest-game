using UnityEngine;
using UnityEngine.SceneManagement;

public class GoToButton : MonoBehaviour
{
    public string goTo;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void onClick()
    {
        SceneManager.LoadScene(goTo);
    }
}
