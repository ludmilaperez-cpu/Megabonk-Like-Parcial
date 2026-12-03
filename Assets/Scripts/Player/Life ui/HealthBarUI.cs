using UnityEngine;
using UnityEngine.UI;

public class HealthBarUI : MonoBehaviour
{
    [SerializeField] private PlayerController player;
    [SerializeField] private Image healthFill;

    [SerializeField] private float smoothSpeed = 5f;

    private void Update()
    {
        float target =
            player.CurrentHealth / player.MaxHealth;

        healthFill.fillAmount =
            Mathf.Lerp(
                healthFill.fillAmount,
                target,
                smoothSpeed * Time.deltaTime
            );
    }
}