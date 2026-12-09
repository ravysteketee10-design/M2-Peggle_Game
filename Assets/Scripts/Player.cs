using UnityEngine;

public class Player : MonoBehaviour
{
    private Vector2 mousePosition;
    public float moveSpeed = 0.1f;

    // Use this for initialization
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetMouseButton(1))
        {
            mousePosition = Input.mousePosition;
            mousePosition = Camera.main.ScreenToWorldPoint(mousePosition);
            transform.position = Vector2.Lerp(transform.position, mousePosition, moveSpeed);
        }

    }
    void OnclickEnter()
    {
        if (Input.GetMouseButton(0))
        { 

        }
    }
    private void OnCollionEnter(Collision2D other)
    {
        //if (other.gameObject.tag == "Circle")
        //{
        //    Debug.Log("test");
        //}
        if (other.gameObject.tag == "Circle" && Input.GetMouseButton(1))
        {
            Debug.Log("test");
        }

    }

}