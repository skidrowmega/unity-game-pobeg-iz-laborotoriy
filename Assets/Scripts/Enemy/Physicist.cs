using System.Collections;
using UnityEngine;

public class Physicist: EnemyAll
{
    [Header("Все Префабы")]
    [SerializeField] GameObject projectileprefab;
    [SerializeField] GameObject areaVisual;
    [SerializeField] GameObject CubeVisual;
    [SerializeField] PhysicistStats stats;

    [Header("Увеличение статов по сравнению с базовыми")]
    [SerializeField] float MainScale = 1f;
    [SerializeField] float SpeedScale = 0.9f;
    [SerializeField] float DistanceScale = 8f;

    [Header("Стан")]
    [SerializeField] float StanFollowTime = 1f;
    [SerializeField] float StanFireTime = 0.3f;
    [SerializeField] float nextAttackStanTime = 0f;
    [SerializeField] float RadiusStan = 10f;
    [SerializeField] GameObject stunEffectPrefab;

    float StanTime;
    float ReloadStan;
    float DamageStan;
    float DmgGravPush;
    float GravPushStrength;
    float ReloadGrav;

    [Header("Толчок")]
    [SerializeField] float GravPushFollowTime = 1f;
    [SerializeField] float GravPushFireTime = 0.5f;
    [SerializeField] float nextAttackGravTime = 0f;
    [SerializeField] GameObject gravPushRocksPrefab;

    public override void Initialize()
    {
        base.Initialize();
        MaxHealthpoints = stats.baseHP * MainScale * DifficultyScale;
        HealthPoints = MaxHealthpoints;
        Damage = stats.baseDamage * MainScale * DifficultyScale;
        DamageStan = stats.baseDamage * DifficultyScale;
        DmgGravPush = stats.baseDamage * DifficultyScale;
        Speed = stats.baseSpeed * SpeedScale;
        AttackDuration = stats.baseAttackDuration * SpeedScale;
        attackCooldown = stats.baseAttackCooldown * SpeedScale;
        ReloadStan = stats.basePhysicistStanReload * SpeedScale;
        ReloadGrav = stats.basePhysicistPushReload * SpeedScale;
        attackDistance = stats.baseAttackDistance * DistanceScale;
        GravPushStrength = stats.basePhysicistPushPushForce;
        StanTime = stats.basePhysicistStanStanTime;
    }

    public override void Update()
    {
        base.Update();
        TryGravitationalPush();
        TryStan();
        TryAttack();
    }
    
    protected override void Attack()
    {
        Vector3 spawnPos = transform.position + Vector3.up * 1f + transform.forward * 0.01f;
        Sin bullet = Instantiate(projectileprefab, spawnPos, transform.rotation).GetComponent<Sin>();
        bullet.Shooter = this;
        bullet.direction = transform.forward;
        bullet.damage = Damage;
        bullet.PushStrength = 0;
    }

    public void TryGravitationalPush()
    {
        if (!isAttacking && Time.time >= nextAttackGravTime && distanceToPlayer <= attackDistance)
        {
            print("Firing off GravPush");
            isAttacking = true;
            nextAttackGravTime = Time.time + ReloadGrav;

            animator.Play("GravitationalPush");
            StartCoroutine(GravitationalPushTimer());

        }
    }
    public void GravitationalPush(Vector3 center,Vector3 BoxDimensions,Quaternion BoxRotation)
    {
        Collider[] hitColliders = Physics.OverlapBox(center, BoxDimensions, BoxRotation);
        foreach (Collider hit in hitColliders)
        {
            if (hit.GetComponent<Player>())
            {
                player.TakeDamage(DmgGravPush, transform.position, this, GravPushStrength, DamageType.Unparriable);
            }
        }
    }

    protected void TryStan()
    {
        if (!isAttacking && Time.time >= nextAttackStanTime && distanceToPlayer <= attackDistance)
        {
            print("Firing off stan");
            isAttacking = true;
            if (agent.isActiveAndEnabled && agent.isOnNavMesh)
                agent.ResetPath();
            animator.Play("Stan");
            nextAttackStanTime = Time.time + ReloadStan;
            Invoke(nameof(StartStanTimerCorutine), 1f);
        }
    }

    public void StartStanTimerCorutine() 
    {
        StartCoroutine(StanTimer());
    }
    public void Stan(Vector3 stunposition)
    {
        if ((player.transform.position-stunposition).magnitude<=RadiusStan)
        player.TakeDamage(DamageStan, stunposition, this, PushForce, DamageType.Unparriable,StanTime);
    }
    protected void StanStop()
    {
        player.UnStun();
    }

    IEnumerator GravitationalPushTimer()
    {
        float BoxLength = 50f;
        float BoxWidth = 3f;
        Vector3 levelposplayer = player.transform.position;
        Vector3 levelposenemy = transform.position;
        levelposplayer.y = levelposenemy.y;
        Vector3 lookingatplayer = (levelposplayer - levelposenemy).normalized;
        float groundY = transform.position.y + 0.05f;
        if (Physics.Raycast(transform.position + Vector3.up * 1.5f, Vector3.down, out RaycastHit hit, 10f))
        {
            groundY = hit.point.y + 0.05f;
        }
        Vector3 BoxPosition = Vector3.Lerp((lookingatplayer) * BoxLength / 2 + transform.position, transform.position, 0.5f);
        BoxPosition.y = groundY;
        GameObject Box = Instantiate(CubeVisual, BoxPosition, Quaternion.LookRotation(lookingatplayer));
        Vector3 newboxscale = Box.transform.localScale;
        newboxscale.z = BoxLength;
        newboxscale.x = BoxWidth; 
        Box.transform.localScale = newboxscale;
        SpriteRenderer BoxColor = Box.GetComponentInChildren<SpriteRenderer>();
        print(BoxColor.gameObject.name);
        float elapsed = 0f;
        Color startColor = BoxColor.color;
        startColor.a = 0;
        startColor.r = 0;
        Color targetColor = startColor;
        targetColor.a = 0.8f;
        targetColor.r = 0.5f;
        while (elapsed < GravPushFollowTime)
        {
            elapsed += Time.deltaTime;
            if (areaVisual != null)
            {
                levelposplayer = player.transform.position;
                levelposenemy = transform.position;
                levelposplayer.y = levelposenemy.y;
                lookingatplayer = (levelposplayer - levelposenemy).normalized;
                BoxColor.color = Color.Lerp(startColor, targetColor, elapsed / GravPushFollowTime);
                if (Physics.Raycast(transform.position + Vector3.up * 1.5f, Vector3.down, out hit, 10f))
                {
                    groundY = hit.point.y + 0.05f;
                }
                BoxPosition = Vector3.Lerp((lookingatplayer) * BoxLength + transform.position, transform.position, 0.5f);
                BoxPosition.y = groundY;

                Box.transform.position = BoxPosition;
                Box.transform.rotation = Quaternion.LookRotation(lookingatplayer);
            }
            yield return null;

        }
        targetColor.a = 1;
        targetColor.r = 1;
        BoxColor.color = Color.Lerp(startColor, targetColor, 1);
        yield return new WaitForSeconds(GravPushFireTime);
        GravitationalPush(BoxPosition,Box.transform.localScale,Box.transform.rotation);
        if (gravPushRocksPrefab != null)
        {
            Vector3 spawnPos = transform.position + lookingatplayer * 1.5f;
            spawnPos.y = transform.position.y + 0.05f;

            Instantiate(gravPushRocksPrefab, spawnPos, Quaternion.LookRotation(lookingatplayer));
        }
        Invoke(nameof(ResetAttack), AttackDuration);
        Destroy(Box);

    }

    IEnumerator StanTimer()
    {
        Vector3 AreaPosition = player.transform.position;
        if (Physics.Raycast(player.transform.position + Vector3.up * 1.5f, Vector3.down, out RaycastHit hit, 10f))
        {
            AreaPosition = hit.point + Vector3.up * 0.05f;
        }
        else
        {
            AreaPosition.y = transform.position.y + 0.05f;
        }
        GameObject Area = Instantiate(areaVisual, AreaPosition, transform.rotation);
        Area.transform.localScale = new Vector3(RadiusStan*2, 1f, RadiusStan*2);
        SpriteRenderer AreaColor = Area.GetComponentInChildren<SpriteRenderer>();
        float elapsed = 0f;
        Color startColor = AreaColor.color;
        startColor.a = 0;
        startColor.r = 0;
        Color targetColor = startColor;
        targetColor.a = 0.8f;
        targetColor.r = 0.5f;
        while (elapsed < StanFollowTime)
        {
            elapsed += Time.deltaTime;
            if (areaVisual != null)
            {
                AreaColor.color = Color.Lerp(startColor, targetColor, elapsed / StanFollowTime);
            }
            yield return null;
        }
        targetColor.a = 1;
        targetColor.r = 1;
        AreaColor.color = Color.Lerp(startColor, targetColor, 1);
        yield return new WaitForSeconds(StanFireTime);
        Stan(AreaPosition);
        if (stunEffectPrefab != null)
        {
            Instantiate(stunEffectPrefab, AreaPosition, Quaternion.Euler(0f, Random.Range(0f, 360f), 0f));
        }
        Invoke(nameof(ResetAttack),AttackDuration);
        Destroy(Area);
    }

    protected override void CreateDrops()
    {
        Coin.GetComponent<CurrencyItem>().Value = Random.Range(3, 7);
        base.CreateDrops();
    }
}
