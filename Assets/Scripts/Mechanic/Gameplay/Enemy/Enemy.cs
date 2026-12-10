using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class Enemy : MonoBehaviour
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
    private Enermy data;
    [SerializeField] private Stats enemyStat;
    public int ID;

    //Prefab Configure
    [SerializeField] private int selectIndex = 0;
    [SerializeField] private Vector2 direction; //ทิศทางเดิน

    private bool isDead;
    private void Awake()
    {
        health.OnDied.AddListener(Died);
        isDead = false;
    }

    void Start()
    {
        data = EnermyDataBase.enermylist[selectIndex];
        enemyStat = new Stats(data);
        ID = data.ide;
        health.SetMaxHp(data.hpe);
        health.Elixir();
    }

    void FixedUpdate()
    {
        if (isDead) return;
        rb.velocity = direction * enemyStat.Speed;
    }

    private void LateUpdate()
    {
        if (isDead) return;
        if (Time.time > attackCooldown)
        {
            attackCooldown = Time.time + enemyStat.AttackSpeed;
            Attack();
        }
    }

    private void Attack()
    {
        Collider2D[] cols = Physics2D.OverlapBoxAll(hitBox.transform.position, hitBox.size, 0);
        //นำข้อมูลขนาดและตำแหน่งของ Hitbox มาใช้ระบบตรวจจับการทับของวัตถุColliderใดๆที่อยู่ตามที่กำหนด (Hitbox) ซึ่งเจออะไรมามันก็จะมีทั้งมหมด
        bool isHit = false;
        foreach (var target in cols)
        {
            if (target.CompareTag(TAG_PLAYER))
            {
                isHit = true;
                if (target.TryGetComponent(out IDamagable damagable))
                {
                    damagable.TakeDamage(enemyStat.Attack);
                }
            }

        }
        if (isHit)
        {
            AnimAttack(); //เราจะเล่นท่าตีครั้งเดียว แต่ถ้าไม่เช็คว่าเคย if ตีเข้าไหมก็จะตีตลอด
        }

    }

    //อะไรที่ตายตัว ใช้ const ประกาศจะแก้ไขไม่ได้ แต่ประสิทธิภาพดีกว่า (ในการประมวลผลและRamมังนะ แต่ระดับแค่ milisecond)
    private const string TAG_TOWER = "TowerHero";
    private const string TAG_PLAYER = "Hero";
    private int targetCount;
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
                    
                    tower.TakeDamage(enemyStat.Attack);
                }
                SelfDestruct();
                return; //สั่งตายเลย ออกจากฟังก์ชั่นไปเลยก่อนจะดีกว่า
            case TAG_PLAYER:
                isTarget = true;
                //ไม่ต้องรู้จักว่า คลาส E1 H4 E8 ขอแค่ถ้ามี Interface ชื่อ IDamagable
                if (collision.TryGetComponent(out IDamagable damagable))
                {
                   
                    damagable.TakeDamage(enemyStat.Attack);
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
                enemyStat.Speed = 0;
            }
            if (isAttack)
            {
                AnimAttack();
            }
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        switch (collision.tag)
        {
            case TAG_PLAYER:
                targetCount--;
                break;
            case TAG_TOWER:

                break;
            default:
                break;
        }
        if(targetCount == 0)
        {
            enemyStat.Speed = data.speede;
            AnimWalk();
        }
    }

    private void Died()
    {
        isDead = true;
        anim.ResetTrigger("Walk"); //ล้างคา Trigger
        anim.ResetTrigger("Attack"); //ล้างคา Trigger
        StartCoroutine(TriggerDead());
    }

    private IEnumerator TriggerDead()
    {
        yield return new WaitForEndOfFrame();
        anim.SetTrigger("Dead");
        yield return new WaitForSeconds(1.5f);
        if (LoadsceneDungeons.isDungeon)
        {
            Values.Instance.sessionScore += data.rewardScore;
        }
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
