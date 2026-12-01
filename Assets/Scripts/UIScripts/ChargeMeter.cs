using UnityEngine;

public class ChargeMeter : MonoBehaviour
{
    [SerializeField] RectTransform chargeMaskTransform;
    private float chargePercent = 0f;
    [SerializeField] float barHeight;
    [SerializeField] GameObject fullChargeIcon;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        chargeMaskTransform.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, barHeight*chargePercent);
        if (chargePercent >= 1f)
        {
            fullChargeIcon.SetActive(true);
        } else
        {
            fullChargeIcon.SetActive(false);
        }
    }

    public void SetChargePercent(float c)
    {
        chargePercent = c;
    }
}
