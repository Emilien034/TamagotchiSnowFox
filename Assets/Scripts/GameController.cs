using System;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class GameController : MonoBehaviour
{
    [SerializeField] float _hunger;
    [SerializeField] float _health;
    [SerializeField] float _hygiene;
    [SerializeField] Image _healthBar;
    [SerializeField] Image _hungerBar;
    [SerializeField] Image _hygieneBar;

    float _maxHunger;
    float _maxHealth;
    float _maxHygiene;

    void Start()
    {
        Time.timeScale = 1;
        Debug.Log("Starting");

        _hunger = 10;
        _health = 10;
        _hygiene = 10;

        _maxHunger = _hunger;
        _maxHealth = _health;
        _maxHygiene = _hygiene;

        InvokeRepeating(nameof(DecrementStats), 1, 1);
        UpdateStatusBars(0, 0, "all");
    }

    public static void LoadMainScene()
    {
        SceneManager.LoadScene("MainScene");
    }

    void GameOverCheck()
    {
        if (_hunger <= 0 && _health <= 0 && _hygiene <= 0)
        {
            SceneManager.LoadSceneAsync("GameOverScene", LoadSceneMode.Additive);
            Time.timeScale = 0;
        }
    }

    void DecrementStats()
    {
        _hunger -= 1;
        _health -= 1;
        _hygiene -= 1;

        GameOverCheck();
        UpdateStatusBars(0, 0, "all");
    }

    public void IncrementHunger()
    {
        if (_hunger < _maxHunger)
        {
            _hunger += 1;
        }

        UpdateStatusBars(_hunger, _maxHunger, "hunger");
    }

    public void IncrementHealth()
    {
        if (_health < _maxHealth)
        {
            _health += 1;
        }

        UpdateStatusBars(_health, _maxHealth, "health");
    }

    public void IncrementHygiene()
    {
        if (_hygiene < _maxHygiene)
        {
            _hygiene += 1;
        }

        UpdateStatusBars(_hygiene, _maxHygiene, "hygiene");
    }

    void UpdateStatusBars(float statValue, float maxStatValue, string status)
    {
        float barSize = statValue / maxStatValue;
        
        switch(status)
        {
            case "health":
                _healthBar.GetComponent<Image>().fillAmount = barSize;
                break;
            case "hunger":
                _hungerBar.GetComponent<Image>().fillAmount = barSize;
                break;
            case "hygiene":
                _hygieneBar.GetComponent<Image>().fillAmount = barSize;
                break;
            case "all":
                _hygieneBar.GetComponent<Image>().fillAmount = Convert.ToSingle(_hygiene / _maxHygiene);
                _hungerBar.GetComponent<Image>().fillAmount = Convert.ToSingle(_hunger / _maxHunger);
                _healthBar.GetComponent<Image>().fillAmount = Convert.ToSingle(_health / _maxHealth);
                break;
        }
    }
}
