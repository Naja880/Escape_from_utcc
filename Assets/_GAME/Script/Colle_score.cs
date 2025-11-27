using UnityEngine;

[RequireComponent(typeof(Collider))]
public class CollectibleStone : MonoBehaviour
{
    public int score = 1;
    bool collected;

    void Awake()
    {
        var c = GetComponent<Collider>();
        c.isTrigger = true;
    }

    void OnTriggerEnter(Collider other)
    {
        if (collected) return;
        if (!other.CompareTag("Player")) return;

        collected = true;
        GameManager.I?.AddScore(score);
        gameObject.SetActive(false);   // หรือ Destroy(gameObject);
    }
}