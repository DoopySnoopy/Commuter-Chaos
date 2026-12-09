using UnityEngine;

public class wanderingNPC : MonoBehaviour
{
    public GameObject pointA;
    public GameObject pointB;
    public float reachThreshold = 0.3f;
    private Rigidbody2D rb;
    private Transform currentPoint;
    private SpriteRenderer sr;
    public float speed;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();
        if (pointA != null && pointB != null)
        {
            currentPoint = pointB.transform;
        }
    }

    void Update()
    {
        if (currentPoint == null || rb == null) return;

        bool movingRight = currentPoint.position.x > transform.position.x;
        rb.linearVelocity = new Vector2(movingRight ? speed : -speed, rb.linearVelocity.y);

        if (sr != null)
        {
            sr.flipX = !movingRight;
        }

        float xDistance = Mathf.Abs(transform.position.x - currentPoint.position.x);

        if (xDistance < reachThreshold)
        {
            if (currentPoint == pointB.transform && pointA != null)
            {
                currentPoint = pointA.transform;
            }
            else if (currentPoint == pointA.transform && pointB != null)
            {
                currentPoint = pointB.transform;
            }
        }
    }
}
