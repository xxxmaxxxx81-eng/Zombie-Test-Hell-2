using UnityEngine;

public class ChangeLayer : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.gameObject.GetComponent<TakingDamage>() != null)
        {
            collision.gameObject.layer = gameObject.layer;
        }
    }
}
