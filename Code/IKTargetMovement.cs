using UnityEngine;

public class IKTargetMovement : MonoBehaviour
{
    public float speed = 5.0f;

    void Update()
    {
        float move = speed * Time.deltaTime;

        if (Input.GetKey(KeyCode.LeftArrow))
        {
            transform.position += Vector3.left * move;
        }
        if (Input.GetKey(KeyCode.RightArrow))
        {
            transform.position += Vector3.right * move;
        }

        if (Input.GetKey(KeyCode.UpArrow))
        {
            transform.position += Vector3.up * move;
        }
        if (Input.GetKey(KeyCode.DownArrow))
        {
            transform.position += Vector3.down * move;
        }

        if (Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.Z)) 
        {
            transform.position += Vector3.forward * move;
        }
        if (Input.GetKey(KeyCode.S))
        {
            transform.position += Vector3.back * move;
        }
    }
}