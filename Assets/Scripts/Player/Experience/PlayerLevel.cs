using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(AudioSource))]
public class PlayerLevel : MonoBehaviour
{
    [Header("Level")]
    [SerializeField] private int level = 1;
    [SerializeField] private int experience;

    [Header("Audio")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip expPickupClip;
    [SerializeField] private bool randomizePitch = true;
    [SerializeField] private Vector2 pitchRange = new Vector2(0.95f, 1.08f);

    private int TO_LEVEL_UP => level * 100;

    private void Awake()
    {
        if (audioSource == null)
            audioSource = GetComponent<AudioSource>();

        audioSource.playOnAwake = false;
    }

    public void AddExperience(int amount)
    {
        experience += amount;
        PlayExpSound();

        Debug.Log("EXP: " + experience);

        CheckLevelUp();
    }

    private void PlayExpSound()
    {
        if (audioSource == null || expPickupClip == null) return;

        audioSource.pitch = randomizePitch? Random.Range(pitchRange.x, pitchRange.y): 1f;

        audioSource.PlayOneShot(expPickupClip);
    }

    public void CheckLevelUp()
    {
        while (experience >= TO_LEVEL_UP)
        {
            experience -= TO_LEVEL_UP;
            level++;

            if (GameManager.instance != null)
            {
                GameManager.instance.SetCurrentLevel(level);
                GameManager.instance.ChangeState(GameManager.GameState.CardSelection);
            }

            Debug.Log("LEVEL UP " + level);
        }
    }

    private void Update()
    {
        // SOLO PARA PRUEBAS: L para sumar la experiencia necesaria y subir de nivel
        if (Keyboard.current != null && Keyboard.current.lKey.wasPressedThisFrame)
        {
            AddExperience(TO_LEVEL_UP);
        }
    }

    public int GetCurrentLevel() => level;
    public int GetCurrentExperience() => experience;
    public int GetExpRequired() => TO_LEVEL_UP;
}