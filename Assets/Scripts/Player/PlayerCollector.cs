using UnityEngine;

/// <summary>
/// Acumula las monedas de la partida y las suma al guardado cuando la partida termina
/// (GameOver o Victory) o cuando el player se destruye.
/// </summary>
public class PlayerCollector : MonoBehaviour
{
    [Header("Audio")]
    [SerializeField] private AudioSource _audioSource;
    [SerializeField] private AudioClip _coinClip;
    [SerializeField] private bool _randomizePitch = true;
    [SerializeField] private Vector2 _pitchRange = new Vector2(0.95f, 1.06f);

    public float RunCoins { get; private set; }

    // Guarda cuántas monedas consiguió el jugador en la última partida
    public float LastRunCoins { get; private set; }

    private GameManager gameManager;

    private void Awake()
    {
        if (_audioSource == null)
            _audioSource = GetComponent<AudioSource>();
    }

    private void Start()
    {
        gameManager = GameManager.instance;

        if (gameManager != null)
            gameManager.OnStateChanged += OnStateChanged;
    }

    private void OnDestroy()
    {
        if (gameManager != null)
            gameManager.OnStateChanged -= OnStateChanged;

        BankCoins();
    }

    private void OnStateChanged(GameManager.GameState state)
    {
        if (state == GameManager.GameState.GameOver ||
            state == GameManager.GameState.Victory)
        {
            BankCoins();
        }
    }

    public void AddCoins(float amount)
    {
        RunCoins += amount;
        PlayCoinSound();

        Debug.Log(
            $"[PlayerCollector] +{amount} (total de la partida: {RunCoins})");
    }

    private void PlayCoinSound()
    {
        if (_audioSource == null || _coinClip == null) return;

        _audioSource.pitch = _randomizePitch
            ? Random.Range(_pitchRange.x, _pitchRange.y)
            : 1f;

        _audioSource.PlayOneShot(_coinClip);
    }

    public void BankCoins()
    {
        if (RunCoins <= 0f)
            return;

        // Guardamos el resultado de la partida para el Rewarded Ad
        LastRunCoins = RunCoins;

        float banked = RunCoins;

        // Se resetea para evitar duplicados
        RunCoins = 0f;

        EventManager.RaiseCoinsChanged(
            SaveManager.LastLoadedGameData.coins + banked
        );

        Debug.Log(
            $"[PlayerCollector] {banked} monedas sumadas al guardado");
    }
}