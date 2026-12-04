using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
[RequireComponent(typeof(AudioSource))]
public class PlayerController : MonoBehaviour, IPlayerEvents
{
    private Vector2 _input;
    private Vector2 _keyboardInput;
    [Tooltip("Joystick virtual en pantalla. Si se deja vacio se busca solo en la escena")]
    [SerializeField] Terresquall.VirtualJoystick _joystick;
    [SerializeField] CharacterController _charController;
    private Vector3 _direction;
    [SerializeField] Transform _camera;

    [Header("Audio")]
    [SerializeField] private AudioSource _audioSource;
    [SerializeField] private AudioClip _hurtClip;
    [SerializeField] private bool _randomizePitch = true;
    [SerializeField] private Vector2 _pitchRange = new Vector2(0.95f, 1.06f);

    [SerializeField] float _rotationSpeed = 500f;
    private Camera _mainCamera;

    [SerializeField] float _speed;

    public float Speed { get; set; }

    [SerializeField] float _maxHealth;
    public float MaxHealth { get; set; }
    public float CurrentHealth { get; set; }

    [SerializeField] float _damage = 10f;
    public float Damage { get; set; }

    [Tooltip("Multiplicador de velocidad de ataque (1 = normal, 1.5 = 50% mas rapido)")]
    [SerializeField] float _attackSpeed = 1f;
    public float AttackSpeed { get; set; }

    /// <summary>Daño actual respecto al base: 1 = sin mejoras, 1.5 = +50%.</summary>
    public float DamageMultiplier => _damage > 0f ? Damage / _damage : 1f;

    public event Action OnModifyStats;

    public void ResetStats()
    {
        AttackSpeed = _attackSpeed;
        Speed = _speed;
        MaxHealth = _maxHealth;
        Damage = _damage;
    }

    public float GetStat(PlayerStat stat)
    {
        switch (stat)
        {
            case PlayerStat.MaxHealth: return MaxHealth;
            case PlayerStat.Speed: return Speed;
            case PlayerStat.Damage: return Damage;
            case PlayerStat.AttackSpeed: return AttackSpeed;
            default: return 0f;
        }
    }

    public void ModifyStat(PlayerStat stat, float value, bool isPercentage = false)
    {
        float delta = isPercentage ? GetStat(stat) * value / 100f : value;

        switch (stat)
        {
            case PlayerStat.MaxHealth:
                MaxHealth += delta;
                CurrentHealth += delta;
                break;
            case PlayerStat.Speed: Speed += delta; break;
            case PlayerStat.Damage: Damage += delta; break;
            case PlayerStat.AttackSpeed: AttackSpeed += delta; break;
        }

        OnModifyStats?.Invoke();
    }

    public bool IsDead { get; private set; }

    public void TakeDamage(float amount)
    {
        if (IsDead || amount <= 0f) return;

        CurrentHealth = Mathf.Max(0f, CurrentHealth - amount);
        if (CurrentHealth <= 0f) Die();
    }

    private void PlayHurtSound()
    {
        if (_audioSource == null || _hurtClip == null) return;

        _audioSource.pitch = _randomizePitch ? UnityEngine.Random.Range(_pitchRange.x, _pitchRange.y) : 1f;
        _audioSource.PlayOneShot(_hurtClip);
    }

    private void Die()
    {
        IsDead = true;
        if (GameManager.instance != null)
            GameManager.instance.ChangeState(GameManager.GameState.GameOver);
    }

    private float _gravity = -9.81f;
    [SerializeField] float _gravityMultiplier;
    private float _velocity;

    [SerializeField] float _jumpPower;
    private int _jumpCount;
    [SerializeField] int _maxJumpCount;

    private bool IsBlocked()
    {
        bool adShowing = AdsRewarded.Instance != null && AdsRewarded.Instance.IsAdShowing;
        bool notPlaying = GameManager.instance != null &&
                          GameManager.instance.GetCurrentState() != GameManager.GameState.Playing;

        return IsDead || adShowing || notPlaying;
    }

    private void Awake()
    {
        _maxHealth = RemoteConfigManager.Instance.baseMaxHealth;
        _charController = GetComponent<CharacterController>();
        _mainCamera = Camera.main;
        if (_joystick == null) _joystick = FindFirstObjectByType<Terresquall.VirtualJoystick>(FindObjectsInactive.Include);
        ResetStats();
        UpgradeManager.ApplyTo(this);
        CurrentHealth = MaxHealth;
    }

    private void OnGUI()
    {
        GUI.Label(new Rect(10, 10, 400, 25), $"Vida: {CurrentHealth} / {MaxHealth}");
        GUI.Label(new Rect(10, 30, 400, 25), $"Velocidad: {Speed}");
        GUI.Label(new Rect(10, 50, 400, 25), $"Daño: {Damage}");
        GUI.Label(new Rect(10, 70, 400, 25), $"Vel. ataque: {AttackSpeed:0.00}");
    }

    private void Update()
    {
        if (IsBlocked())
            return;

        ReadInput();
        ApplyRotation();
        ApplyGravity();
        ApplyMovement();
    }

    private void ApplyGravity()
    {
        if (IsGrounded() && _velocity < 0f)
        {
            _velocity = -1f;
        }
        else
        {
            _velocity += _gravity * _gravityMultiplier * Time.deltaTime;
        }

        _direction.y = _velocity;
    }

    private void ReadInput()
    {
        Vector2 joystickInput = (_joystick != null && _joystick.isActiveAndEnabled) ? _joystick.GetAxis() : Vector2.zero;
        _input = joystickInput.sqrMagnitude > 0f ? Vector2.ClampMagnitude(joystickInput, 1f) : _keyboardInput;

        if (_input.sqrMagnitude == 0f)
        {
            _direction.x = 0f;
            _direction.z = 0f;
        }
    }

    private void ApplyRotation()
    {
        if (_input.sqrMagnitude == 0) return;

        _direction = Quaternion.Euler(0f, _mainCamera.transform.eulerAngles.y, 0f) * new Vector3(_input.x, 0f, _input.y);
        var targetRotation = Quaternion.LookRotation(_direction, Vector3.up);

        transform.rotation = Quaternion.RotateTowards(transform.rotation, targetRotation, _rotationSpeed * Time.deltaTime);
    }

    private void ApplyMovement()
    {
        _charController.Move(_direction * Speed * Time.deltaTime);
    }

    public void Move(InputAction.CallbackContext context)
    {
        if (IsBlocked()) return;
        _keyboardInput = context.ReadValue<Vector2>();
    }

    public void Jump(InputAction.CallbackContext context)
    {
        if (IsBlocked()) return;
        if (!context.started) return;
        TryJump();
    }

    public void TryJump()
    {
        if (IsBlocked()) return;
        if (!IsGrounded() && _jumpCount >= _maxJumpCount) return;
        if (_jumpCount == 0) StartCoroutine(WaitForLanding());

        _jumpCount++;
        _velocity = _jumpPower;
    }

    private IEnumerator WaitForLanding()
    {
        yield return new WaitUntil(() => !IsGrounded());
        yield return new WaitUntil(IsGrounded);

        _jumpCount = 0;
    }

    private bool IsGrounded() => _charController.isGrounded;
}
