using UnityEngine;
using System;
using System.Collections;
using System.Collections.Generic;

public class RocketController : MonoBehaviour
{

    public float moveSpeed = 5f;

    public GameObject bulletPrefab;
    public float bulletSpeed = 10f;
    public int maxShots = 10;
    public float reloadDelay = 3f;
    public bool canShoot = true;


    public int bulletPoolSize = 20;
    private List<GameObject> bulletPool = new List<GameObject>();

    public AudioClip shootSound;
    public AudioClip explosionSound;
    private AudioSource audioSource;

    public GameObject diamondPrefab;

    public static event Action OnDeath;
    public static event Action<string> OnHit;
    public static event Action<string> OnCollect;

    private Camera mainCam;

    void Start()
    {
        mainCam = Camera.main;
        CreateBulletPool();
        audioSource = GetComponent<AudioSource>();
    }

    void Update()
    {
        HandleMovement();
        ClampToScreen();

        if (Input.GetKeyDown(KeyCode.Space) && canShoot)
        {
            StartCoroutine(ShootRoutine());
        }
    }

    void HandleMovement()
    {
        float x = -Input.GetAxisRaw("Vertical");
        float y = Input.GetAxisRaw("Horizontal");
        Vector3 dir = new Vector3(x, y, 0).normalized;
        transform.Translate(dir * moveSpeed * Time.deltaTime);
    }

    void ClampToScreen()
    {
        Vector3 pos = transform.position;
        Vector3 viewPos = mainCam.WorldToViewportPoint(pos);
        viewPos.x = Mathf.Clamp01(viewPos.x);
        viewPos.y = Mathf.Clamp01(viewPos.y);
        transform.position = mainCam.ViewportToWorldPoint(viewPos);
    }

    private void CreateBulletPool()
    {
        for (int i = 0; i < bulletPoolSize; i++)
        {
            GameObject bullet = Instantiate(bulletPrefab);
            bullet.SetActive(false);
            bulletPool.Add(bullet);
        }
    }

    private GameObject GetBulletFromPool()
    {
        foreach (GameObject bullet in bulletPool)
        {
            if (!bullet.activeInHierarchy)
            {
                return bullet;
            }
        }
        GameObject newBullet = Instantiate(bulletPrefab);
        bulletPool.Add(newBullet);
        return newBullet;
    }

    IEnumerator ShootRoutine()
    {
        canShoot = false;
        if (shootSound != null) audioSource.PlayOneShot(shootSound);
        GameManager.Instance.SetShootUI(false);
        for (int i = 0; i < maxShots; i++)
        {
            GameObject bullet = GetBulletFromPool();
            bullet.transform.position = transform.position + transform.up * 0.5f;
            bullet.transform.rotation = transform.rotation * Quaternion.Euler(0, 0, 90);
            bullet.SetActive(true);

            Rigidbody2D rb = bullet.GetComponent<Rigidbody2D>();
            rb.velocity = transform.up * bulletSpeed;

            StartCoroutine(DisableBulletAfterDelay(bullet, 3f));
            yield return new WaitForSeconds(0.1f);
        }

        yield return new WaitForSeconds(reloadDelay);
        canShoot = true;
        GameManager.Instance.SetShootUI(true);
    }

    IEnumerator DisableBulletAfterDelay(GameObject bullet, float delay)
    {
        yield return new WaitForSeconds(delay);
        if (bullet != null)
            bullet.SetActive(false);
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Meteor"))
        {
            OnDeath?.Invoke();
            OnHit?.Invoke("Meteor");
        }
        else if (other.CompareTag("UFO") || other.CompareTag("Comet"))
        {
            OnHit?.Invoke(other.tag);
        }
        else if (other.CompareTag("Diamond"))
        {
            OnCollect?.Invoke("Diamond");
            other.gameObject.SetActive(false);
        }
    }

    private void OnEnable()
    {
        BulletController.OnBulletHit += HandleBulletHit;
    }

    private void OnDisable()
    {
        BulletController.OnBulletHit -= HandleBulletHit;
    }

    void HandleBulletHit(GameObject target, string tag)
    {
        if (explosionSound != null) audioSource.PlayOneShot(explosionSound);
        if (tag == "Comet" && diamondPrefab != null)
        {
            Instantiate(diamondPrefab, target.transform.position, Quaternion.identity);
        }
        Destroy(target);
    }
}
