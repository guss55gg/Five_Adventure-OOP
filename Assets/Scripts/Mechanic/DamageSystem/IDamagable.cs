using System.Collections;
using System.Collections.Generic;
using UnityEngine;

//เป็นแค่โครงสร้าง อย่าเขียนไรเพิ่ม ยกเว้นเพิ่มหลักการซึ่งก็ไม่น่าจะมี
public interface IDamagable
{
    /* เอกสารเพิ่มเติม เพื่อทำความเข้าใจ
     * https://www.blognone.com/node/20173
     * https://gamedevbeginner.com/interfaces-in-unity/
    */

    public void TakeDamage(float damage);
}
