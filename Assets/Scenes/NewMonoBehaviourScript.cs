using UnityEngine;

public class NewMonoBehaviourScript : MonoBehaviour
{
    float moveSpeed = 0f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        moveSpeed = 2f;
    }

    // Update is called once per frame
    void Update()
    {
        transform.position += new Vector3(moveSpeed, 0f, 0f) * Time.deltaTime;
        Debug.Log(transform.position);
    }
}
