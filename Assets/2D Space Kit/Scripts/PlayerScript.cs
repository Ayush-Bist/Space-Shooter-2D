using UnityEngine;

public class PlayerScript : MonoBehaviour
{
    public float speed = 10f;

    [Header("Missile")]
    public GameObject missile;
    public Transform missileSpawnPosition;
    public float destroyTime = 5f;
    public Transform muzzleSpawnPosition;

    void Update()
    {
        PlayerMovement();
        PlayerShoot();
    }

    void PlayerMovement()
    {
        float xPos = Input.GetAxis("Horizontal");
        Vector3 movement = new Vector3(xPos,0,0) * speed * Time.deltaTime;
        transform.Translate(movement);
    }

    void PlayerShoot()
    {
        if(Input.GetKeyDown(KeyCode.Space))
        {
            GameObject gm = Instantiate(missile, missileSpawnPosition);
            GameObject muzzle = Instantiate(GameManager.instance.muzzleFlash, muzzleSpawnPosition);
            gm.transform.SetParent(null);
            Destroy(gm, destroyTime);
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Enemy"))
        {
            GameObject blast = Instantiate(GameManager.instance.explosion, transform.position, transform.rotation);
        Destroy(blast, 2f);
        Destroy(collision.gameObject);
        GameManager.instance.ShowGameOverScreenDelayed(1f);
        Destroy(gameObject);        
        }

        if (collision.gameObject.CompareTag("Boundary"))
        {
            GameObject blast = Instantiate(GameManager.instance.explosion, transform.position, transform.rotation);
            Destroy(blast, 2f);
            Destroy(gameObject);
            GameManager.instance.ShowGameOverScreenDelayed(2f);
        }
    }
}
