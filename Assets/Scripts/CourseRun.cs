using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class CourseRun : MonoBehaviour
{
    public CourseCamera cameraRig;
    public GameObject winUI;
    public TMP_Text score, title, hint, result, resultTitle;
    public Sprite sparkle;
    public AudioClip collectClip;
    public string courseName;
    public Door exit;
    public int Collected { get; private set; }
    public int Total { get; private set; }
    public bool Finished { get; private set; }
    Player player;
    int level;
    float hintUntil;

    void Start()
    {
        player = GetComponent<Player>();
        level = gameObject.scene.buildIndex;
        Total = FindObjectsByType<Carrot>().Length;
        Refresh();
    }

    public void Refresh()
    {
        score.text = $"{Collected} / {Total}";
        title.text = $"{level}   {courseName}" + (exit ? (exit.isOpen ? "   /   OPEN" : "   /   FIND KEY") : "");
    }

    public void Hint(string message)
    {
        hint.text = message;
        hint.transform.parent.gameObject.SetActive(true);
        hintUntil = Time.time + 1.6f;
    }

    void Update()
    {
        if (hint.transform.parent.gameObject.activeSelf && Time.time > hintUntil)
            hint.transform.parent.gameObject.SetActive(false);
    }

    public void Collect(Vector3 where)
    {
        Collected++;
        Refresh();
        Pickup(where);
        if (Collected == Total) Hint("All carrots!");
    }

    public void Pickup(Vector3 where)
    {
        player.PlaySFX(collectClip, .4f);
        Spark(where, new Color(1, .77f, .28f));
    }

    public void Spark(Vector3 where, Color color) => StartCoroutine(Burst(where, color));

    IEnumerator Burst(Vector3 where, Color color)
    {
        var stars = new Transform[5];
        for (int i = 0; i < stars.Length; i++)
        {
            var star = new GameObject("Spark").AddComponent<SpriteRenderer>();
            star.sprite = sparkle;
            star.sortingOrder = 12;
            star.color = color;
            stars[i] = star.transform;
            stars[i].rotation = Quaternion.Euler(0, 0, i * 72);
        }
        for (float t = 0; t < 1; t += Time.deltaTime * 3.5f)
        {
            foreach (var star in stars)
            {
                star.position = where + star.up * (.16f + t * .52f) + Vector3.up * t * .32f;
                star.localScale = Vector3.one * ((1 - t) * .68f);
            }
            yield return null;
        }
        foreach (var star in stars) Destroy(star.gameObject);
    }

    public void Finish()
    {
        if (Finished || player.heart <= 0) return;
        Finished = true;
        int next = Mathf.Min(level + 1, SceneManager.sceneCountInBuildSettings - 1);
        string key = "BestCarrots." + level;
        int best = Mathf.Max(Collected, PlayerPrefs.GetInt(key));
        PlayerPrefs.SetInt(key, best);
        PlayerPrefs.SetInt("LevelReached", Mathf.Max(next, PlayerPrefs.GetInt("LevelReached", 1)));
        PlayerPrefs.Save();

        result.text = $"{Collected} / {Total}    <size=65%>BEST  {best}</size>";
        resultTitle.text = level == SceneManager.sceneCountInBuildSettings - 1
            ? "Adventure complete!" : (Collected == Total ? "Perfect harvest!" : "Level clear!");
        hint.transform.parent.gameObject.SetActive(false);
        player.PlaySFX(collectClip);
        winUI.SetActive(true);
        Time.timeScale = 0;
    }
}
