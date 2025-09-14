using UnityEngine;
using System.Collections;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;
    public GameObject meteorPrefab, diamondPrefab, ufoPrefab, cometPrefab;
    public GameObject rocket;
    public int maxHealth = 100;
    public int currentHealth;
    public int score = 0;

    private Camera cam;
    private bool gameOver = false;

    public GameObject shootUI;
    public GameObject waitUI;
    public Text health;
    public Text scoreText;
    public GameObject loseUI;

    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

    void Start()
    {
        Instantiate(rocket);
        cam = Camera.main;
        currentHealth = maxHealth;

        RocketController.OnDeath += HandleDeath;
        RocketController.OnHit += HandleHit;
        RocketController.OnCollect += HandleCollect;

        StartCoroutine(SpawnLoop(meteorPrefab, "Meteor", 2f, 4f));
        StartCoroutine(SpawnLoop(diamondPrefab, "Diamond", 5f, 10f));
        StartCoroutine(SpawnLoop(ufoPrefab, "UFO", 6f, 12f));
        StartCoroutine(SpawnCometsLoop());
    }


    void HandleDeath()
    {
        if (!gameOver)
        {
            currentHealth = 0;
            EndGame("Z·sah meteorom ñ okamûit· smrù.");
        }
    }

    void HandleHit(string tag)
    {
        if (gameOver) return;

        if (tag == "UFO" || tag == "Comet")
        {
            currentHealth -= 25;
            Debug.Log($"Z·sah {tag}. Aktu·lny health: {currentHealth}");
            health.text = currentHealth.ToString();

            if (currentHealth <= 0)
            {
                EndGame($"Z·sah {tag}, zdravie kleslo na nulu.");
            }
        }
    }

    void HandleCollect(string tag)
    {
        if (tag == "Diamond")
        {
            score += 10;
            Debug.Log($"ZÌskan˝ diamant! SkÛre: {score}");
            scoreText.text = score.ToString();
        }
    }

    void EndGame(string reason)
    {
        gameOver = true;
        Debug.Log($"Koniec hry! {reason}");
        Time.timeScale = 0f;
        loseUI.SetActive(true);
    }


    IEnumerator SpawnLoop(GameObject prefab, string tag, float minDelay, float maxDelay)
    {
        while (!gameOver)
        {
            float delay = Random.Range(minDelay, maxDelay);
            yield return new WaitForSeconds(delay);
            SpawnRandomOutside(prefab, tag);
        }
    }

    IEnumerator SpawnCometsLoop()
    {
        while (!gameOver)
        {
            yield return new WaitForSeconds(10f);
            int count = Random.Range(3, 6);
            for (int i = 0; i < count; i++)
            {
                SpawnComet(cometPrefab);
            }
        }
    }

    void SpawnRandomOutside(GameObject prefab, string tag)
    {
        Vector2 pos = GetOutsideScreenPosition();
        GameObject obj = Instantiate(prefab, pos, Quaternion.identity);
        obj.tag = tag;

        Rigidbody2D rb = obj.GetComponent<Rigidbody2D>();
        Vector2 dir = (rocket.transform.position - obj.transform.position).normalized;
        rb.velocity = dir * Random.Range(2f, 4f);

        Destroy(obj, 10f);
    }

    void SpawnComet(GameObject prefab)
    {
        Vector2 viewPos = new Vector2(1.1f, 1.1f); 
        Vector2 worldPos = cam.ViewportToWorldPoint(viewPos);

        GameObject comet = Instantiate(prefab, worldPos, Quaternion.identity);
        comet.tag = "Comet";

        Vector2 dir = (rocket.transform.position - comet.transform.position).normalized;
        comet.GetComponent<Rigidbody2D>().velocity = dir * Random.Range(3f, 5f);

        Destroy(comet, 10f);
    }


    Vector2 GetOutsideScreenPosition()
    {
        Vector2 dir = Random.insideUnitCircle.normalized;
        Vector3 center = cam.ViewportToWorldPoint(new Vector3(0.5f, 0.5f, 0));
        return (Vector2)center + dir * 10f;
    }

    void OnDestroy()
    {
        RocketController.OnDeath -= HandleDeath;
        RocketController.OnHit -= HandleHit;
        RocketController.OnCollect -= HandleCollect;
    }

    public void SetShootUI(bool setActive)
    {
        if(setActive == true)
        {
            shootUI.SetActive(true);
            waitUI.SetActive(false);
        } else
        {
            shootUI.SetActive(false);
            waitUI.SetActive(true);
        }
    }

    public void QuitGame()
    {
        SceneManager.LoadScene(0);
    }

    public void RestartGame()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene(1);
    }
}
