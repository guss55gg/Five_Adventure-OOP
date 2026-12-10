using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class DungeonValue : MonoBehaviour
{
    [SerializeField] TextMeshProUGUI ScoreSum;

    public void Update()
    {
        ScoreSum.text = DBManager.star.ToString();
    }
}
