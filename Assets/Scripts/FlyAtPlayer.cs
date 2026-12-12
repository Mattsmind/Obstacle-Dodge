using UnityEngine;

public class FlyAtPlayer : MonoBehaviour
{
    [SerializeField] Transform player;
    [SerializeField] float attackSpeed = 1f;

    float projectileSpeed;

    Vector3 playerPosition;

    private void Awake()
    {
        gameObject.SetActive(false);
    }

    void Start()
    {
        playerPosition = player.transform.position;
    }

    void Update()
    {
        MoveToPlayer();

        DestroyWhenReached();
    }

    void MoveToPlayer()
    {
        projectileSpeed = attackSpeed * Time.deltaTime;

        transform.position = Vector3.MoveTowards(transform.position, playerPosition, projectileSpeed);
    }

    void DestroyWhenReached()
    {
        if (transform.position == playerPosition)
        {
            Destroy(gameObject);
        }
    }
}
