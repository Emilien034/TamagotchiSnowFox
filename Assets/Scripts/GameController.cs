using UnityEngine;

public class GameController : MonoBehaviour
{
    [SerializeField] int _hunger;
    [SerializeField] int _health;
    [SerializeField] int _hygiene;

    int _maxHunger;
    int _maxHealth;
    int _maxHygiene;

    void Start()
    {
        InvokeRepeating(nameof(DecrementStats), 1, 1);
        _maxHunger = _hunger;
        _maxHealth = _health;
        _maxHygiene = _hygiene;

    }

    void DecrementStats()
    {
        _hunger -= 1;
        _health -= 1;
        _hygiene -= 1;
    }

    public void IncrementHunger()
    {
        _hunger += 1;
    }

    public void IncrementHealth()
    {
        _health += 1;
    }

    public void IncrementHygiene()
    {
        _hygiene += 1;
    }
}
