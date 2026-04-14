using UnityEngine;
using Cinemachine;
using System.Collections;

public class map_transition : MonoBehaviour
{
    [SerializeField] private PolygonCollider2D map_boundary;
    [SerializeField] private CinemachineConfiner2D confiner2D;
    [SerializeField] private Direction direction;
    [SerializeField] private float offset = 3.0f;

    enum Direction { Up, Down, Left, Right }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        Transform root = collision.transform.root;
        if (!root.CompareTag("Player")) return;

        StartCoroutine(Transition(root.GetComponent<Rigidbody2D>()));
    }

    private IEnumerator Transition(Rigidbody2D rb)
    {
        // 1️⃣ Switch bounds
        confiner2D.m_BoundingShape2D = map_boundary;
        confiner2D.InvalidateCache();

        // 2️⃣ Wait one physics frame (CRITICAL)
        yield return new WaitForFixedUpdate();

        // 3️⃣ Move player INSIDE new bounds
        Vector2 newPos = rb.position;

        switch (direction)
        {
            case Direction.Up:    newPos.y += offset; break;
            case Direction.Down:  newPos.y -= offset; break;
            case Direction.Left:  newPos.x -= offset; break;
            case Direction.Right: newPos.x += offset; break;
        }

        rb.MovePosition(newPos);
    }
}
