using UnityEngine;

public class CollectGold : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        if(other.gameObject.CompareTag("Player"))
        {
            other.gameObject.GetComponent<PlayerCoins>().CollectGold();
            Destroy(this.gameObject);
        }
    }
}