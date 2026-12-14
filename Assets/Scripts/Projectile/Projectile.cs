using UnityEngine;

public enum BulletType
{
    Normal,
    Ricochet
}

public abstract class Projectile : MonoBehaviour
{
    [SerializeField] int Speed = 1;
    [SerializeField] int LifeTime = 10;
    public float damage = 1;
    public float PushStrength = 0;
    public Vector3 direction;
    public BulletType type;
    public DamageType damageType = DamageType.Normal;
    public Entity Shooter;
    [SerializeField] int MaxRicochetCount=3;
    int RicochetCount;


    protected virtual void Awake()
    {
        if(LifeTime!=-1)Destroy(gameObject, LifeTime);
    }
    public virtual void HitEntity(Entity target)
    {
        if (Shooter)
        {
            if (!target.CompareTag(Shooter.tag))
            {
                Destroy(gameObject);
                target.TakeDamage(damage, target.transform.position - direction, Shooter, PushStrength, damageType);
            }
        }
        else
        {
            target.TakeDamage(damage, target.transform.position - direction, null, PushStrength, damageType);
            Destroy(gameObject);
        }
        
    }

    public virtual void HitObject(Collider target)
    {
        Destroy(gameObject);
    }


    protected virtual void CheckForCollision()
    {
        Ray ray = new Ray(transform.position, direction);
        RaycastHit hit;
        if (!Physics.Raycast(ray, out hit, Time.deltaTime * Speed + .5f)) return;
        Entity target = hit.transform.GetComponent<Entity>();
        if (target)
        {
            Player player = target.GetComponent<Player>();
            if (player)
            {
                if (player.isparrying())
                {
                    direction *= -1;
                    Shooter = player;
                }
                if (player.IsDodging)
                {
                    //print("DODGED A BULLET!");
                    return;
                }
                else HitEntity(player);
            }
            else
                HitEntity(target);
        }
        else
        {
            if (type == BulletType.Ricochet)
            {
                if (MaxRicochetCount != -1)
                    if (RicochetCount > MaxRicochetCount) Destroy(gameObject);
                RicochetCount++;
                ReflectBullet(hit.normal);
            }
            else
            {
                Destroy(gameObject);
            }
        }

    }
    protected virtual void MoveBullet()
    {
        transform.position += direction.normalized * Speed * Time.deltaTime;
    }

    protected virtual void ReflectBullet(Vector3 normal)
    {
        direction = Vector3.Reflect(direction, normal);
        direction.y = 0;
        direction.Normalize();
    }

    private void Update()
    {
        CheckForCollision();
        MoveBullet();
    }
}
