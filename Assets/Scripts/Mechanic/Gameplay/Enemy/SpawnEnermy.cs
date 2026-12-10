using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpawnEnermy : MonoBehaviour
{
    public GameObject[] enemyPrefab;
    public int maxSpawn;
    public float spawnTime = 2;
    private float timer;
    public Transform Spawnpoint;
    public int currentSpawned;
    public int currentSequence;

    public bool limitEnemy;

    private void Start()
    {
        timer = Time.deltaTime;
    }

    void Update()
    {
        timer -= Time.deltaTime;

        if (timer < 0)
        {
            SpawnEnemy();
        }
    }
    void SpawnEnemy()
    {                                   
        if (currentSpawned >= maxSpawn && limitEnemy)
        {
            return;
        }
        var enemy = Instantiate(RandomEnemy(),Spawnpoint);
        enemy.transform.position += new Vector3(0, 0, Random.Range(-0.1f, 0.1f));
        currentSpawned++; //นับจำนวน
        currentSequence++; //รันเลขลำดับ
        if(currentSequence > enemyPrefab.Length)
        {
            currentSequence = 0; //reset
        }
        timer = spawnTime;
    }

    private GameObject RandomEnemy() //สุ่มเลือก Prefab
    {
        int randomIndex = Random.Range(0, enemyPrefab.Length); //สุ่มเลขจาก 0 ถึงขนาดของ Array
        return enemyPrefab[randomIndex];
    }

    private GameObject SpecificEnemy(int index) //เลือก Prefab แบบเจาะจงตัวเลข
    {
        return enemyPrefab[index];
    }

    private GameObject SequenceEnemy() //เลือก Prefab แบบตามลฃำดับ เช่น 1 2 3 จบ 1 2 3 ลูป
    {
        return enemyPrefab[currentSequence];
    }
 
}
