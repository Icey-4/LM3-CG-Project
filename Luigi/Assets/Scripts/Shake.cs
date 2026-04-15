using UnityEngine;

public class Shake : MonoBehaviour
{
    public Material stop;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {


        if (Input.GetKeyDown(KeyCode.B))
        {
            GetComponent<Renderer>().material = stop;
        }

    }
}

