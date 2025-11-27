using UnityEngine;
using UnityEngine.Events;

public class PlayerController : MonoBehaviour
{
    public int hp = 10;
    public UnityEvent OnDeath;
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    public void Damage(int damage)
    {
        this.hp -= damage;
        if (this.hp < 0)
        {
          Death();
        }
    }
    public void Death()
    {
        this.hp = 0;
        OnDeath?.Invoke();
    }
}
