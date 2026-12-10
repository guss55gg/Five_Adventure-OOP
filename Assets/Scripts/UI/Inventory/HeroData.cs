using System.Collections;
using UnityEngine;

[CreateAssetMenu(fileName = "New Hero", menuName = "Custom/Data/Create Hero")]
public class HeroData : ScriptableObject
{
    public int HeroId;
    public Sprite icon;
    [System.Serializable]
    public struct Status
    {
        public float Health;
        public float Speed;
        public float AttackSpeed;
        public int AttackPower;

        public override string ToString()
        {
            return string.Format("HP:{0}, SPD:{1},\n ATK:{2}, ASPD:{3}",Health,Speed,AttackPower,AttackSpeed);
        }
    }
    [SerializeField] private Status status;

    //พ่วง Prefab
    [SerializeField] private GameObject heroPrefab;

    public Status GetStatus()
    {
        return status;
    }

    public GameObject SpawnHero(Transform container)
    {
        return Instantiate(heroPrefab, container);
    }

    public GameObject SpawnHero(Vector3 position,Quaternion rotation = default)
    {
        return Instantiate(heroPrefab, position, rotation);
    }
}
