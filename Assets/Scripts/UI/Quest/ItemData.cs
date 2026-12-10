using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "New item", menuName = "Quest system / Create new item")]
public class ItemData : ScriptableObject
{
    public int itemId;
    public string itemName;
}
