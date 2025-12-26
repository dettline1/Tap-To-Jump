using UnityEngine;

public class Obstacle : MonoBehaviour
{
    public float speed = 5f;
    private ObjectPool pool;
    private GameManager gameManager;
    private bool hasScored = false;

    void Start()
    {
        pool = FindObjectOfType<ObjectPool>();
        gameManager = FindObjectOfType<GameManager>();
    }

    void Update()
    {
        transform.Translate(Vector3.left * speed * Time.deltaTime);

        // Начисляем очки, когда препятствие проходит мимо игрока
        if (transform.position.x < 0 && !hasScored && gameManager != null)
        {
            hasScored = true;
            gameManager.AddScore(1);
        }

        // Возвращаем в пул, когда препятствие уходит за пределы
        if (transform.position.x < -20f)
        {
            if (pool != null)
            {
                pool.ReturnObject(gameObject);
            }
            else
            {
                Destroy(gameObject);
            }
        }
    }
}