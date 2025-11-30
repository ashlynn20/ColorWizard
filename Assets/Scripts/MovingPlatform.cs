using UnityEngine;

public class MovingPlatform : MonoBehaviour
{
    public float speed = 2f;
    public Transform[] points;
    private int currentPointIndex = 0;

    public Rigidbody2D rb;
    public Vector2 currentVelocity;
    private Vector2 lastPosition;

    void Start()
    {
        if (points.Length == 0) return;

        rb = GetComponent<Rigidbody2D>();
        rb.position = points[0].position;
        lastPosition = rb.position;

    }

    void FixedUpdate()
    {
        if(Vector2.Distance(transform.position, points[currentPointIndex].position) < 0.01f)
        {
            currentPointIndex++;
            if(currentPointIndex >= points.Length)
            {
                currentPointIndex = 0;
            }
        }
        Vector2 target = points[currentPointIndex].position;
        rb.MovePosition(Vector2.MoveTowards(rb.position, target, speed * Time.deltaTime));

        currentVelocity = (rb.position - lastPosition) / Time.deltaTime;
        lastPosition = rb.position;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        var characterMove = collision.gameObject.GetComponent<CharacterMove>();
        if (characterMove != null)
        {
            characterMove.SetCurrentPlatform(this);
        }
    }

    private void OnCollisionExit2D(Collision2D collision)
    {
        var characterMove = collision.gameObject.GetComponent<CharacterMove>();
        if (characterMove != null)
        {
            characterMove.SetCurrentPlatform(null);
        }
    }
}
