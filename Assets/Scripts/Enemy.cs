using UnityEngine;

public class Enemy : MonoBehaviour
{
    public float moveSpeed = 2f;

    private void Update()
    {
        transform.Translate(Vector2.left * moveSpeed * Time.deltaTime);
    }
}
