using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MovingPlatform : MonoBehaviour
{

    public Transform pointA;
    public Transform pointB;

    public float moveSpeed = 2f;
    public float direction = 1f;
    public bool buttonType = false;
    public bool buttonDown = false;
    public Vector3 velocity;

    private Vector3 lastPosition;

    private Vector3 nextPosition;
    // Start is called before the first frame update
    void Start()
    {
        nextPosition = pointB.position;
        lastPosition = transform.position;
        velocity = Vector3.zero;
    }

    // Update is called once per frame
    void Update()
    {
        var oldPos = transform.position;
        if (buttonType)
        {
            if (!buttonDown)
            {
                transform.position = Vector3.MoveTowards(transform.position, pointA.position, moveSpeed * Time.deltaTime);
            }
            else
            {
                if (transform.position != pointB.position) {
                    transform.position = Vector3.MoveTowards(transform.position, pointB.position, moveSpeed * Time.deltaTime);
                }
            }

        }
        else
        {
            transform.position = Vector3.MoveTowards(transform.position, nextPosition, moveSpeed * Time.deltaTime);
            if (transform.position == nextPosition)
            {
                direction = -direction;
                nextPosition = (nextPosition == pointA.position) ? pointB.position : pointA.position;
            }
        }
        
    }
    
}
