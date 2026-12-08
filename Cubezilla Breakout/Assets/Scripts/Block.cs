using UnityEngine;

public class Block : MonoBehaviour
{
    [SerializeField] protected int hitPoints = 1;
    protected virtual void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Cubezilla"))
        {
            TakeHit();
        }
    }

    protected virtual void TakeHit()
    {
        hitPoints--;

        if (hitPoints <= 0)
        {
            BreakBlock();
        }
    }

    protected virtual void BreakBlock()
    {
        Destroy(gameObject);
    }
}
