using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class Health : MonoBehaviour
{
    public UnityEvent OnDied;
    public UnityEvent<float> OnHealthChange; //ใช้ข้อความหรืออะไรที่เลขเต็มๆ
    public UnityEvent<float> OnHealthPercentage; //ใช้หลอด %
    private float m_hp;
    private float m_maxHp;
    private bool isDead = false;
    public float Hp
    {
        get
        {
            return m_hp;
        }
    }

    public float MaxHp
    {
        get
        {
            return m_maxHp;
        }
    }
    public float Percentage
    {
        get
        {
            return m_hp / m_maxHp;
        }
    }

    //ทำงานแค่ครั้งที่เรียก
    public void AddHp(float hp)
    {
        m_hp += hp;
        OnHealthChange?.Invoke(Hp);
        OnHealthPercentage?.Invoke(Percentage);
    }

    public void RemoveHp(float hp)
    {
        if (isDead) return; //ไม่รับการลดเลือดอีกแล้ว เพราะตายแล้ว
        m_hp -= hp;
        OnHealthChange?.Invoke(Hp);
        OnHealthPercentage?.Invoke(Percentage);
        if (Hp <= 0)
        {
            isDead = true;
            OnDied?.Invoke();
        }
    }

    public void SetMaxHp(float max)
    {
        m_maxHp = max;
    }

    /// <summary>
    /// ฟื้นฟูเลือดเต็ม
    /// </summary>
    public void Elixir()
    {
        m_hp = MaxHp;
        OnHealthChange?.Invoke(Hp);
        OnHealthPercentage?.Invoke(Percentage);
    }
}
