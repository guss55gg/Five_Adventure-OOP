using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class DungeonsTowerHealth : MonoBehaviour, IDamagable
{
    [SerializeField] AudioSource losesound;
    public float healthHero;
    public int maxhealthHero = 100;
    private float percentage;
    public Slider sliderhero;
    public GameObject Lose;
    public string Name;

    void Start()
    {
        healthHero = maxhealthHero;
    }

    // Update is called once per frame
    public void TakeDamage(float damage)
    {
        healthHero -= damage;
        percentage = healthHero / maxhealthHero;
        sliderhero.value = percentage;
        if (healthHero <= 0)
        {
            losesound.Play();
            Lose.SetActive(true);   
            DBManager.star += Values.Instance.sessionScore; //ชนะแล้วนำคะแนนไปรวม [Total แปลว่า รวมล
            Values.Instance.sessionScore = 0; //Reset score ทำไมอันนี้ถึงเป็น0คับ [session เสมือนรอบนั้นล 
            StartCoroutine(waitload());
        }
    }

    private IEnumerator waitload()
    {
        yield return new WaitForSeconds(3);
        Loadscens();
    }

    private void Loadscens()
    {
        Soundmanagers.Instance.PlayMusic(true);
        SceneManager.LoadScene(Name);
    }
}



