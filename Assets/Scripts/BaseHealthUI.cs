using UnityEngine;
using TMPro;

public class BaseHealthUI : MonoBehaviour
{
    [Header("Base Health References")]
    public Health dogBaseHealth;
    public Health catBaseHealth;

    [Header("UI Text")]
    public TextMeshProUGUI dogBaseText;
    public TextMeshProUGUI catBaseText;

    void Start()
    {
        UpdateHealthUI();
    }

    void Update()
    {
        UpdateHealthUI();
    }

    void UpdateHealthUI()
    {
        if (dogBaseHealth != null)
        {
            UnitStats dogStats = dogBaseHealth.GetComponent<UnitStats>();

            if (dogStats != null && dogBaseText != null)
            {
                dogBaseText.text = dogStats.currentHealth + " / " + dogStats.maxHealth;
            }
        }

        if (catBaseHealth != null)
        {
            UnitStats catStats = catBaseHealth.GetComponent<UnitStats>();

            if (catStats != null && catBaseText != null)
            {
                catBaseText.text = catStats.currentHealth + " / " + catStats.maxHealth;
            }
        }
    }
}