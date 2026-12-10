using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
public class FillTest : MonoBehaviour
{
    public Image test;
    public Slider test2;

    [Range(0f, 1f)]
    public float value;

    private void LateUpdate()
    {
        test.fillAmount = value;
        test2.value = value;
    }
}
