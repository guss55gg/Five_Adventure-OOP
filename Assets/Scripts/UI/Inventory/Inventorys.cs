using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Runtime.Serialization.Formatters.Binary;
using UnityEngine;

public class Inventorys : MonoBehaviour
{
    public static Inventorys Instance;

    public List<HeroData> heroDatas = new List<HeroData>();
    public event Action OnAddHero;

    [SerializeField] private List<HeroStack> heroes;

    private void Awake()
    {
        if (Instance == null)
            Instance = this;
        else if (Instance != this)
            Destroy(gameObject);
    }

    private void Start()
    {
        heroes = new List<HeroStack>();
    }

    public bool HasItem(HeroData hero)
    {
        for (int i = 0; i < heroes.Count; i++)
        {
            if (heroes[i].heroID == hero.HeroId)
            {
                return heroes[i].heroAmount > 0;
            }
        }
        return false;
    }

    public void AddItem(HeroData hero)
    {
        if (hero == null) return; //ป้องกันข้อมูลเปล่า จากปัญหาไม่มีข้อมูลหรืออื่นๆ
        if (!heroDatas.Contains(hero))
        {
            heroDatas.Add(hero);
            heroes.Add(new HeroStack { heroID = hero.HeroId });

        }
        //Manual Loop search
        for (int i = 0; i < heroes.Count; i++)
        {
            if (heroes[i].heroID == hero.HeroId)
            {
                heroes[i].heroAmount++;
                break;
            }
        }
        OnAddHero?.Invoke();
    }

    public void RemoveItem(HeroData hero)
    {
        if (hero == null) return; //ป้องกันข้อมูลเปล่า จากปัญหาไม่มีข้อมูลหรืออื่นๆ
        for (int i = 0; i < heroes.Count; i++)
        {
            if (heroes[i].heroID == hero.HeroId)
            {
                heroes[i].heroAmount--;
                break;
            }
        }
    }

    public HeroData[] GetDatas()
    {
        return heroDatas.ToArray();
    }

    public int GetAmountByID(int id)
    {
        for (int i = 0; i < heroes.Count; i++)
        {
            if (heroes[i].heroID == id)
            {
                return heroes[i].heroAmount;
            }
        }

        return -1;
    }

    #region Database
    [ContextMenu("Test bi")]
    public void Test()
    {
        var binary = OwnHeroes.SerializeToBinary(heroes.ToArray());
        print($"Length: {binary.Length}");
    }
    [ContextMenu("Test Save")]
    public void Save()
    {
        OwnHeroes ownHeroes = new OwnHeroes()
        {
            Stacks = heroes.ToArray()
        };
        StartCoroutine(ownHeroes.SendData());
    }

    public void Load()
    {
        OwnHeroes dat = new OwnHeroes();
        dat.LoadData(res => { heroes = new List<HeroStack>(res.Stacks); });
    }
    #endregion

}

[System.Serializable]
public class HeroStack
{
    public int heroID;
    public int heroAmount;
}

[System.Serializable]
public class OwnHeroes
{
    public HeroStack[] Stacks;

    public IEnumerator SendData()
    {
        WWWForm form = new WWWForm();
        form.AddField("name", DBManager.username);
        form.AddBinaryData("heroes", SerializeToBinary(Stacks));

        WWW www = new WWW("http://localhost/sqlconnect/saveInventory.php", form);
        yield return www;
        if (www.text == "0")
        {
            Debug.Log("Inventory Saved");
        }
        else
        {
            Debug.Log("Save failed. Erorr #" + www.text);
        }
    }

    public IEnumerator LoadData(Action<OwnHeroes> callback)
    {
        WWWForm form = new WWWForm();
        form.AddField("name", DBManager.username);

        WWW www = new WWW("http://localhost/sqlconnect/loadInventory.php", form);
        yield return www;
        if (www.error == null)
        {
            Debug.Log("Response: " + www.text);

            // Process the binary data
            byte[] binaryData = www.bytes;

            Stacks = DeserializeFromBinary(binaryData);
            // Assuming the response is a JSON array of HeroStack objects
            
            HeroStack[] heroStacks = JsonHelper.FromJson<HeroStack>(www.text);

            foreach (HeroStack heroStack in heroStacks)
            {
                Debug.Log("heroID: " + heroStack.heroID + ", heroAmount: " + heroStack.heroAmount);
            }
            
            callback?.Invoke(this);
        }
        else
        {
            Debug.LogError("Error: " + www.error);
        }
    }

    public static byte[] SerializeToBinary(HeroStack[] data)
    {
        BinaryFormatter formatter = new BinaryFormatter();
        using (MemoryStream stream = new MemoryStream())
        {
            formatter.Serialize(stream, data);
            return stream.ToArray();
        }
    }

    public static HeroStack[] DeserializeFromBinary(byte[] binaryData)
    {
        if (binaryData == null)
        {
            return null;
        }

        BinaryFormatter formatter = new BinaryFormatter();
        using (MemoryStream stream = new MemoryStream(binaryData))
        {
            return (HeroStack[])formatter.Deserialize(stream);
        }
    }
}