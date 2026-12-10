using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class FrameWithIcon : MonoBehaviour
{
    [SerializeField] private Image img;

    public void SetIcon(Sprite sprite)
    {
        img.sprite = sprite;
    }
}
