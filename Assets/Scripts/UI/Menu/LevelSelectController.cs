using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class LevelSelectController : MonoBehaviour
{
    public LevelSelectorTH prefab;
    public Transform container;

    public int amount;
    public AudioSource clickSfx;
    public Buttonclick ui;

    private void Start()
    {
        List<Button> buttons = new List<Button>(amount);
        for (int i = 0; i < amount; i++)
        {
            var go = Instantiate(prefab, container);
            if(go.TryGetComponent(out Button btn))
            {
                btn.onClick.AddListener(() => clickSfx.Play());
                buttons.Add(btn);
            }
            go.level = i + 1;
        }
        ui.buttons = buttons.ToArray();
        ui.Init();
    }
}
