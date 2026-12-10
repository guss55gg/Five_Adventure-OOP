using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;


//ตัวรับดาเมจ ต้องเอาสคริปไว้ที่ GameObject ที่มี HitBox (Collider)
public class DamageReceiver : MonoBehaviour, IDamagable
{
    public UnityEvent<float> OnDamage;
    public void TakeDamage(float damage)
    {
        OnDamage?.Invoke(damage); //Event รองรับการนำค่าไปใช้ต่อ ในระบบอื่นๆ เช่น UI HealthPoint
    }
}
