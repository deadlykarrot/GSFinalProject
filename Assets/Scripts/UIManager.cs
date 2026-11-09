using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    [SerializeField] Image greenHealthBar;
    [SerializeField] float healthLerpMax = .25f;

    float healthLerpTime = 0;

    public static UIManager instance { get; private set; }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (instance == null)
            instance = this;
        else
            Destroy(gameObject);
    }

    // Update is called once per frame
    void Update()
    {
        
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
