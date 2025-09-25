using UnityEngine;

public class Missile : MonoBehaviour
{
    public float missileSpeed = 5f;

    void Update()
    {
        transform.Translate(Vector3.up * missileSpeed * Time.deltaTime);
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Enemy"))
        {
            GameObject blast = Instantiate(GameManager.instance.explosion, transform.position, transform.rotation);
            Destroy(blast, 2f);

            GameManager.instance.AddScore(10);

            Destroy(collision.gameObject);
            Destroy(gameObject);
        }
    }
}
