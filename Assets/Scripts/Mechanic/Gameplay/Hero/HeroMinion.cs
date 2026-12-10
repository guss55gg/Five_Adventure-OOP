using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class HeroMinion : MonoBehaviour
{
    [Header("Components")]
    //[SerializeField] private เขียนเยอะหน่อย แต่เหมาะสำหรับตัวแปรที่ไม่ให้คลาสอื่นแก้ได้
    [SerializeField] private Rigidbody2D rb;
    [SerializeField] private Animator anim;
    [SerializeField] private SpriteRenderer sr; //ขี้เกียจ เขียนยาว
    [SerializeField] private Health health;

    [SerializeField] private BoxCollider2D hitBox;
    private float attackCooldown;

    [Header("Data")]
    private Card data;
    public int ID;
    [SerializeField] private Stats heroStat;
    private Stats profile;
    [SerializeField] private int selectIndex = 0;

    [Header("Dead")] //ทำได้สองแบบ
    [SerializeField] private AnimationClip deadClip;
    [SerializeField] private float deadTime = 3f; //ปรับเองให้เร็วขึ้นแล้วแต่ เช่น 0.5

    private enum AttackType
    {
        Hitbox,
        Hitscan,
        Projectile //เขียนไว้เอาเท่ แต่ไม่มียิงลูกปืนใหญ่ขึ้นฟ้าหรอกเนอะ
    }
    [SerializeField] private AttackType attackType = AttackType.Hitbox;

    private void Awake()
    {
        health.OnDied.AddListener(Died);
    }

    void Start()
    {
        switch (dataMode)
        {
            case DataMode.Origin:
                OriginStatus();
                break;
            case DataMode.New:
                break;
            default:
                break;
        }
        /*
        sr = GetComponent<SpriteRenderer>(); //หาตัวเอง
        if(sr == null) //หาไม่เจอ หาลูกต่อ
        {
            sr = GetComponentInChildren<SpriteRenderer>();
        }
        */
    }

    public void OriginStatus()
    {
        data = CardDataBase.cardlist[selectIndex];
        heroStat = new Stats(data);
        health.SetMaxHp(data.hp);
        health.Elixir();
    }

    #region NewSystem2.0
    private enum DataMode
    {
        Origin,
        New
    }
    [SerializeField] private DataMode dataMode = DataMode.Origin;
    public void AssignData(HeroData data)
    {
        var status = data.GetStatus();
        heroStat = new Stats(status);
        health.SetMaxHp(status.Health);
        health.Elixir();
        profile = new Stats(status);
    }
    #endregion

    void FixedUpdate()
    {
        rb.velocity = Vector2.right * heroStat.Speed;
    }

    private void LateUpdate()
    {
        if(Time.time > attackCooldown)
        {
            attackCooldown = Time.time + heroStat.AttackSpeed;
            switch (attackType)
            {
                case AttackType.Hitbox:
                    Attack_Hitbox();
                    break;
                case AttackType.Hitscan:
                    Attack_Hitscan();
                    break;
                case AttackType.Projectile:
                    break;
                default:
                    break;
            }
        }
    }

    private void Attack_Hitbox()
    {
        Collider2D[] cols = Physics2D.OverlapBoxAll(hitBox.transform.position, hitBox.size, 0);
        bool isHit = false;
        foreach (var target in cols)
        {
            //target.tag == "อะไร" ก็ใช้ได้ แต่เห็นเค้าบอกมาว่า CompareTag มีประสิทธิภาพกว่า
            if (target.CompareTag(TAG_ENEMY))
            {
                isHit = true;
                if (target.TryGetComponent(out IDamagable damagable))
                {
                    damagable.TakeDamage(heroStat.Attack);
                }
            }
        }
        if (isHit)
        {
            AnimAttack();
        }
    }

    private void Attack_Hitscan()
    {
        RaycastHit2D[] hits = Physics2D.RaycastAll(hitBox.transform.position, Vector2.right, 20f);
        bool isHit = false;
        foreach (var hit in hits)
        {
            if (hit.collider.CompareTag(TAG_ENEMY))
            {
                isHit = true;
                if (hit.collider.TryGetComponent(out IDamagable damagable))
                {
                    damagable.TakeDamage(heroStat.Attack);
                }
                break; //โดนตัวแรกก็หยุดทำดาเมจแบบเลเซอร์ เพราะมันยิงทะลุ
            }
        }
        if (isHit)
        {
            AnimAttack();
        }
    }

    //อะไรที่ตายตัว ใช้ const ประกาศจะแก้ไขไม่ได้ แต่ประสิทธิภาพดีกว่า (ในการประมวลผลและRamมังนะ แต่ระดับแค่ milisecond)
    private const string TAG_TOWER = "TowerEnermy";
    private const string TAG_ENEMY = "Enemy";
    private int targetCount;
    /* ถ้าจะแก้ไขก็เขียนแบบนี้แทน แต่ถ้าชัวว่าอันนั้นก็ const ไปเลย
    [SerializeField] private string tag_target;
    */

    //OnTrigger เป็นการชน
    private void OnTriggerEnter2D(Collider2D collision)
    {
        //ใช้ Switch case เพราะว่าดูง่ายกว่า และเราใช้การเทียบประเภทเดียวแต่หลายค่า
        bool isStop = true; //ค่าพื้นฐาน เพราะส่วนใหญ่สั่งหยุด
        bool isAttack = true;
        bool isTarget = false;
        switch (collision.tag)
        {
            case TAG_TOWER:
                isTarget = true;
                isStop = false;
                isAttack = false;
                //ใช้แทน GetComponent+if != null
                if (collision.TryGetComponent(out IDamagable tower))
                {
                    //ถ้าIf ผ่านยังไงก็มี

                    tower.TakeDamage(heroStat.Attack);
                }
                SelfDestruct();
                return; //สั่งตายเลย ออกจากฟังก์ชั่นไปเลยก่อนจะดีกว่า
            case TAG_ENEMY:
                isTarget = true;
                //ไม่ต้องรู้จักว่า คลาส E1 H4 E8 ขอแค่ถ้ามี Interface ชื่อ IDamagable
                if(collision.TryGetComponent(out IDamagable damagable))
                {
                    
                    damagable.TakeDamage(heroStat.Attack);
                }
                targetCount++;
                break;
            default:
                break;
        }
        if (isTarget)
        {
            if (isStop) //เหลือบรรทัดเดียว
            {
                heroStat.Speed = 0;
            }
            if (isAttack)
            {
                AnimAttack();
            }
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        //collision.CompareTag(TAG_TOWER) ||
        if (collision.CompareTag(TAG_ENEMY))
        {
            targetCount--;
        }
        if(targetCount == 0)
        {
            heroStat.Speed = profile.Speed;
            AnimWalk();
        }
    }

    private void Died()
    {
        anim.SetTrigger("Dead");
        //StartCoroutine(DeathNote(deadClip.length));
        StartCoroutine(DeathNote(deadTime));
    }

    private IEnumerator DeathNote(float duration)
    {
        yield return new WaitForSeconds(duration);
        SelfDestruct();
    }

    //ทำลายตัวเอง (แยกฟังก์ชั่นจะได้ดูง่ายๆ และเผื่อใช้อีกที่บรรทัดอื่น
    private void SelfDestruct()
    {
        Destroy(gameObject);
    }

    #region Animations
    //พอเขียนเเป็นฟังก์ชั่นแล้วก็แก้ที่เดียว
    private void AnimWalk()
    {
        anim.SetTrigger("Walk");
    }
    private void AnimAttack()
    {
        anim.SetTrigger("Attack");
    }
    #endregion
}
