using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;


//คลาสเสริม                                 ทำให้รองรับการคลิก (เฉพาะ UI Element ใน Canvas)
public class CardEquip : MonoBehaviour, IPointerClickHandler
{
    public event Action OnClick;

    //ฟังก์ชั่นผูกอีเว้นท์เมื่อคลิก
    public void AddListener(Action callback)
    {
        OnClick += callback;
    }

    //เมื่อคลิก
    public void OnPointerClick(PointerEventData eventData)
    {
        OnClick?.Invoke(); //สั่งเรียกอีเว้นท์ทำงาน
    }
}
