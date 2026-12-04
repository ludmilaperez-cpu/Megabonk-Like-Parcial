using System;
using System.Collections;
using TMPro;
using UnityEngine;

public class StaminaSystem : MonoBehaviour
{
    [SerializeField] int _maxStamina;
    [SerializeField] float _timeToRecharge = 100f; // 10 segundos;
    private int _currentStamina;
    private string _currentStaminaKey = "currentStamina";
    private int _staminaToUse;

    DateTime _nextStaminaTime;
    string _nextStaminaTimeKey = "nextStaminaTime";
    DateTime _lastStaminaTime;
    string _lastStaminaTimeKey = "lastStaminaTime";

    bool _isRecharging;

    [SerializeField] TextMeshProUGUI _staminaText = null;
    [SerializeField] TextMeshProUGUI _timerText = null;

    //[SerializeField] string _titleNotif = "Full Stamina";
    //[SerializeField] string _textNotif = "Tenes la stamina full, volve a jugar conmigo :3";
    //[SerializeField] IconSelecter _smallIcon = IconSelecter.icon_reminder;
    //[SerializeField] IconSelecter _largeIcon = IconSelecter.icon_reminderbig;
    //TimeSpan timer;
    //int id;

    bool _hasSetup;

    private void Update()
    {
        if (RemoteConfigManager.Instance.maxStamina > _maxStamina && !_hasSetup)
        {
            StartSetup();
            _hasSetup = true;
        }
    }

    private void Start()
    {
        if (PlayerPrefs.HasKey(_currentStaminaKey) && RemoteConfigManager.Instance.maxStamina > 0)
        {
            StartSetup();
        }
    }

    private void StartSetup()
    {
        _maxStamina = RemoteConfigManager.Instance.maxStamina;
        _staminaToUse = RemoteConfigManager.Instance.staminaCost;

        LoadData();
        StartCoroutine(RechargeStamina());

        if (_currentStamina < _maxStamina)
        {
            //timer = _nextStaminaTime - DateTime.Now;
            //DisplayNotif();
        }
    }

    public bool CanPlay()
    {
        if (_currentStamina - _staminaToUse >= 0) return true;
        else return false;
    }

    IEnumerator RechargeStamina()
    {
        UpdateTimer();
        UpdateStamina();
        _isRecharging = true;

        while (_currentStamina < _maxStamina)
        {
            DateTime currentTime = DateTime.Now;
            DateTime nextTime = _nextStaminaTime;

            bool staminaAdd = false;

            while (currentTime > nextTime)
            {
                if (_currentStamina >= _maxStamina)
                {
                    _currentStamina = _maxStamina;
                    break;
                }

                _currentStamina++;
                staminaAdd = true;
                UpdateStamina();

                DateTime timeToAdd = nextTime;

                if (_lastStaminaTime > nextTime)
                {
                    timeToAdd = _lastStaminaTime;
                }

                nextTime = AddDuration(timeToAdd, _timeToRecharge);
            }

            if (staminaAdd)
            {
                _nextStaminaTime = nextTime;
                _lastStaminaTime = DateTime.Now;
            }

            UpdateTimer();
            UpdateStamina();
            SaveData();

            yield return new WaitForEndOfFrame();
        }

        //if (id != 0) NotificationManager.Instance.CancelNotification(id);
        _isRecharging = false;
    }

    DateTime AddDuration(DateTime date, float duration)
    {
        return date.AddSeconds(duration);
    }

    public void UseStamina()
    {
        if (_currentStamina - _staminaToUse >= 0)
        {
            _currentStamina -= _staminaToUse;
            UpdateStamina();

            //if (id != 0 )NotificationManager.Instance.CancelNotification(id);
            //DisplayNotif();

            if (!_isRecharging)
            {
                _nextStaminaTime = AddDuration(DateTime.Now, _timeToRecharge);
                StartCoroutine(RechargeStamina());
            }

            SaveData();
        }
        else
        {
            Debug.Log("No tengo Stamina!");
        }
    }

    private void UpdateTimer()
    {
        if (_currentStamina >= _maxStamina)
        {
            _timerText.text = "Full Stamina!";

            return;
        }

        TimeSpan timer = _nextStaminaTime - DateTime.Now;

        _timerText.text = timer.Minutes.ToString("00") + ":" + timer.Seconds.ToString("00");
    }

    //private void DisplayNotif()
    //{
    //    id = NotificationManager.Instance.DisplayedNotification(_titleNotif, _textNotif, _smallIcon, _largeIcon,
    //        AddDuration(DateTime.Now, ((_maxStamina - (_currentStamina) + 1) * _timeToRecharge) + 1 + (float)timer.TotalSeconds));
    //}

    private void UpdateStamina()
    {
        _staminaText.text = _currentStamina.ToString() + " / " + _maxStamina.ToString();
    }

    private void SaveData()
    {
        PlayerPrefs.SetInt(_currentStaminaKey, _currentStamina);
        PlayerPrefs.SetString(_nextStaminaTimeKey, _nextStaminaTime.ToString());
        PlayerPrefs.SetString(_lastStaminaTimeKey, _lastStaminaTime.ToString());
    }

    private void LoadData()
    {
        _currentStamina = PlayerPrefs.GetInt(_currentStaminaKey, _maxStamina);

        _nextStaminaTime = StringToDateTime(PlayerPrefs.GetString(_nextStaminaTimeKey));
        _lastStaminaTime = StringToDateTime(PlayerPrefs.GetString(_lastStaminaTimeKey));
    }


    private DateTime StringToDateTime(string date)
    {
        if (string.IsNullOrEmpty(date)) return DateTime.Now;
        else return DateTime.Parse(date);
    }

    void OnApplicationQuit()
    {
        SaveData();
    }

    void OnApplicationPause(bool isPaused)
    {
        if (isPaused) SaveData();
    }

    private void OnDisable()
    {
        SaveData();
    }
}
