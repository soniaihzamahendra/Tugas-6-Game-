using UnityEngine;

public class EnemyFollow : MonoBehaviour
{
    private Transform playerTransform;
    [SerializeField] private float moveSpeed = 3f;

    void Start()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            playerTransform = player.transform;
        }
    }

    void Update()
    {
        if (playerTransform != null)
        {
            Vector3 direction = (playerTransform.position - transform.position).normalized;

            transform.position += direction * moveSpeed * Time.deltaTime;

            if (direction.x > 0) transform.localScale = new Vector3(6, 5, 1); 
            else if (direction.x < 0) transform.localScale = new Vector3(-6, 5, 1);
        }
    }
}