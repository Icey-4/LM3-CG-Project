using UnityEngine;

public class Movement : MonoBehaviour
{
    public float speed = 2.0f;
    private float translation;
    private float straffe;

    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        translation = Input.GetAxis("Vertical") * speed * Time.deltaTime;
        straffe = Input.GetAxis("Horizontal") * speed * Time.deltaTime;
        transform.Translate(straffe, 0, translation);
    }

}


