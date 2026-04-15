using UnityEngine;

public class Spawn : MonoBehaviour
{
    int y;
    public GameObject vfx1;
    public GameObject vfx2;
    public GameObject vfx3;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetMouseButtonDown(0)) { Change(); }
    }

    void Change()
    {
        switch (y)
        {
            case 0:
                vfx1.SetActive(true);
                vfx3.SetActive(false);
                y++;
                break;
            case 1:
                vfx1.SetActive(false);
                vfx2.SetActive(true);
                y++;
                break;
            case 2:
                vfx2.SetActive(false);
                vfx3.SetActive(true);
                y = 0;
                break;


        }
    }
}
