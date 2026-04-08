using UnityEngine;
public class Enemy : BaseEntity
{
    public CircleCollider2D coll;

    public override void TakeDamage(BaseEntity damager)
    {
        Debug.Log(damager.Element);

        int damage = damager.Stats.Power;

        switch (damager.Element)
        {
            case Elements.None:
                break;
            case Elements.Fire:
                damage *= 0;
                break;
            case Elements.Water:
                damage /= 3;
                break;
            case Elements.Earth:
                damage *= 2;
                break;
            case Elements.Air:
                damage = 3;
                break;
            default:
                break;
        }

        stats.TakeDamage(damage);
    }


}

