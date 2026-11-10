using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    [SerializeField] Image greenHealthBar;
    [SerializeField] float healthLerpMax = .25f;
    [SerializeField] GameObject pauseMenu;

    float healthLerpTime = 0;
    bool paused = false;

    public static UIManager instance { get; private set; }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (instance == null)
            instance = this;
        else
            Destroy(gameObject);
        pauseMenu.SetActive(paused);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void PauseGame()
    {
        paused = !paused;
        if (paused)
            Time.timeScale = 0;
        else
            Time.timeScale = 1;
    }

    public void UpdateHealthBar(float health)
    {
        StartCoroutine(UpdateHealth(health));
    }

    IEnumerator UpdateHealth(float health)
    {
        float currentSlide = greenHealthBar.fillAmount;
        while (healthLerpTime < healthLerpMax)
        {
            healthLerpTime += Time.deltaTime;
            float t = healthLerpTime / healthLerpMax;
            greenHealthBar.fillAmount = Mathf.Lerp(currentSlide, health, t);

            yield return null;
        }

        healthLerpTime = 0;
        greenHealthBar.fillAmount = health;
    }
}
