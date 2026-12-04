using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    [SerializeField] Image greenHealthBar;
    [SerializeField] float healthLerpMax = .25f;

    [SerializeField] GameObject pauseMenu;
    [SerializeField] ChargeMeter chargeMeterScript;
    [SerializeField] GameObject dialogueArea;
    [SerializeField] TypewriterScript textBox;
    [SerializeField] Animator gunAnimator;

    [SerializeField] RectTransform dashMeterTransform;


    float healthLerpTime = 0;
    public bool paused = false;

    public static UIManager instance { get; private set; }
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (instance == null)
            instance = this;
        else
            Destroy(gameObject);
        if (pauseMenu != null)
            pauseMenu.SetActive(paused);
    }

    // Update is called once per frame
    //void Update()
    //{
        
    //}

    public void PauseGame(InputAction.CallbackContext context)
    {
        if (context.phase == InputActionPhase.Performed)
        {
            paused = !paused;
            pauseMenu.SetActive(paused);
            if (paused)
            {
                Cursor.lockState = CursorLockMode.None;
                Cursor.visible = true;
                Time.timeScale = 0;
            }
            else
            {
                Cursor.lockState = CursorLockMode.Locked;
                Cursor.visible = false;
                Time.timeScale = 1;
            }
        }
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

    public void SetChargePercent(float c)
    {
        if (chargeMeterScript != null)
            chargeMeterScript.SetChargePercent(c);
        Camera.main.fieldOfView = 60 - (c * 20);
    }

    public void UpdateDashMeter(float percent)
    {
        if (dashMeterTransform){
            if (percent <= 0.0f)
            {
                dashMeterTransform.gameObject.SetActive(false);
            } else
            {
                dashMeterTransform.gameObject.SetActive(true);
                dashMeterTransform.localScale = new Vector3(percent,1f,1f);
            }
        }
    }

    public void OpenDialogue(string dialogue)
    {
        dialogueArea.SetActive(true);
        textBox.StartTypingTemporary(dialogue);
    }

    public void CloseDialogue()
    {
        dialogueArea?.SetActive(false);
    }

    public void FireGun(bool isFiring)
    {
        gunAnimator.SetBool("Fire", isFiring); 
    }

    public void SetGunMovement(bool moving)
    {
        gunAnimator.SetBool("Moving", moving);
    }
}
