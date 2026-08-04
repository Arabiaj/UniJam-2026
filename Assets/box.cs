using System.Collections;
using System.Collections.Generic;
using UnityEngine;
public class Box : MonoBehaviour
{
    private Rigidbody2D rb;
    private Vector3 startPosition;
    private Quaternion startRotation;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        startPosition = transform.position;
        startRotation = transform.rotation;
    }

    void Update()
    {

    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        var p = collision.gameObject.GetComponent<player>();

        if (!p.CanPush())
        {
            p.SetPushing(false);
            return;
        }

        float input = p.GetHorizontalInput();
        if (Mathf.Abs(input) < 0.01f)
        {
            p.SetPushing(false);
            return;
        }

        float directionToBox = Mathf.Sign(transform.position.x - p.transform.position.x);
        if (Mathf.Sign(input) != directionToBox)
        {
            p.SetPushing(false);
            return;
        }

        p.SetPushing(true);

        float targetVelX = input * p.moveSpeed * p.pushSpeedMultiplier;
        rb.velocity = new Vector2(targetVelX, rb.velocity.y);
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        var p = collision.gameObject.GetComponent<player>();
        if (p != null)
        {
            p.SetPushing(false);
        }
    }

    public void ResetToStart()
    {
        transform.position = startPosition;
        transform.rotation = startRotation;
        if (rb != null)
        {
            rb.velocity = Vector2.zero;
            rb.angularVelocity = 0f;
        }
    }
}
