using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class TowerHeroHealth : MonoBehaviour, IDamagable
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
            PlaySound(true);
            Lose.SetActive(true);
            StartCoroutine(waitload());
        }
    }
    private void PlaySound(bool play)
    {
        if(play)
        {
            losesound.Play();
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
        PlaySound(false);
        SceneManager.LoadScene(Name);
    }
}


