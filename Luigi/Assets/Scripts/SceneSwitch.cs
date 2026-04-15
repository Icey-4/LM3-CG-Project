using UnityEngine;
using UnityEngine.SceneManagement;

public class SceneSwitch : MonoBehaviour
{
    public static SceneSwitch Instance;
    int x;

    private void Awake()
    {
        Instance = this;
        DontDestroyOnLoad(gameObject);
    }
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.P))
        {
            Switcher();
        }
    }

    void Switcher()
    {

        switch (x)
        {
            case 0:
                SceneManager.LoadScene("SampleScene");
                x++;
                break;
            case 1:
                SceneManager.LoadScene("LuigiAlt");
                x--;
                break;
        }
    }
}
