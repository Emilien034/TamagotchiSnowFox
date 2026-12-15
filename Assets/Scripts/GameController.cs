using UnityEngine;

public class GameController : MonoBehaviour
{
    [SerializeField] int _hunger;
    [SerializeField] int _health;
    [SerializeField] int _hygiene;

    

    void Start()
    {
        InvokeRepeating(nameof(DecrementStats), 1, 1);
    }

    void DecrementStats()
    {
        _hunger -= 1;
        _health -= 1;
        _hygiene -= 1;
    }
    
    public void IncrementStat(string stat, int amount)
    {
        switch(stat)
        {
            case "hunger":
                _hunger += amount;
                break;
            case "health":
                _health += amount;
                break;
            case "hygiene":
                _hygiene += amount;
                break;
        }
    }
}
