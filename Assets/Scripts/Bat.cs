using UnityEngine;

public class Bat : BaseEntity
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
                damage *= 3;
                break;
            case Elements.Water:
                damage /= 0;
                break;
            case Elements.Earth:
                damage *= 1;
                break;
            case Elements.Air:
                damage = 2;
                break;
            default:
                break;
        }

        stats.TakeDamage(damage);
    }


}
