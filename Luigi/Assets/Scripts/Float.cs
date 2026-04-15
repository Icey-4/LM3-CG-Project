using UnityEngine;

public class Float : MonoBehaviour
{
    Vector3 pos;
    public GameObject portal;
    bool floating;
    void Start()
    {
        pos = new Vector3(-19, 0, 21.5f);
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.K))
        {
            portal.SetActive(true);
            floating = true;
        }

        if (floating)
        {
            transform.position = Vector3.MoveTowards(transform.position, pos, 2 * Time.deltaTime);
        }
    }
}
