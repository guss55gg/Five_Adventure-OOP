using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
public class TowerEnermyHealth : MonoBehaviour , IDamagable
{
    [SerializeField] AudioSource winsound;
    public float healthEnermy;
    public GameObject Win;
    public int maxhealthEnermy = 100;
    private float percentage;
    public Slider sliderEnermy;
    public string Name;
    void Start()
    {
        healthEnermy = maxhealthEnermy;
        isDead = false;
    }
    bool isDead = false;
    public void TakeDamage(float damage)
    {
        if (isDead) return;
        healthEnermy -= damage;
        percentage = healthEnermy / maxhealthEnermy;
        sliderEnermy.value = percentage;
        if (healthEnermy <= 0)
        {
            isDead = true;
            PlaySound(true);
            Win.SetActive(true);
            Unlocklevel();
            StartCoroutine(waitload());
        } 
    }

    private void PlaySound(bool play)
    {
        if (play)
        {
            winsound.Play();
        }
    }
    public IEnumerator waitload()
    {
        yield return new WaitForSeconds(5f);
        Loadscens();
    }

    public void Loadscens()
    {
        Soundmanagers.Instance.PlayMusic(true);
        PlaySound(false);
        SceneManager.LoadScene(Name);
    }

    [ContextMenu("Cheat Win")] //ต้องเป็น Editor คลิกขวาใน Inspector เท่านั้นถึงจะใช้ได้
    private void Cheat()
    {

        Win.SetActive(true);
        Unlocklevel();
        if(winsound != null) winsound.Play();
        lastReward();
        StartCoroutine(waitload());
    }

    [SerializeField] private int firstcrystalreward = 100;
    [SerializeField] private int firstgoldreward = 25;
    [SerializeField] private int firstdimondreward = 50;

    [SerializeField] private int lastcrystalreward = 25;
    [SerializeField] private int lastgoldreward = 5;
    [SerializeField] private int lastdimondreward = 10;

    [SerializeField] private float firstexp = 50f;
    [SerializeField] private float lasatexp = 10f;
    public void lastReward()
    {
        DBManager.AddExp(lasatexp);
        //Progressbar1.Instance.UpdateProgress(0.2f);
        DBManager.crystal += lastcrystalreward;
        DBManager.gold += lastgoldreward;
        DBManager.dimond += lastdimondreward;
    }

    public void firstReward()
    {
        DBManager.AddExp(firstexp); 
        //Progressbar1.Instance.UpdateProgress(0.5f);
        DBManager.crystal += firstcrystalreward;
        DBManager.gold += firstgoldreward;
        DBManager.dimond += lastdimondreward;
    }

    void Unlocklevel()
    { 
        if (PlayerPrefs.HasKey("Unlock") == false)
        {
            PlayerPrefs.SetInt("Unlock", 0);
        }
        //Alpha.QuestManager.Instance.LevelComplete(LevelSelectorTH.selectedLevel); //ชนะด่านปัจจุบัน
        var levelUp = LevelSelectorTH.selectedLevel + 1; //ปลดล้อคด่านถัดไป
        var ด่านปัจจุบัน = LevelSelectorTH.selectedLevel;
        var ด่านสูงสุดที่เคยเล่น = PlayerPrefs.GetInt("Unlock");
        //Test case : lv4 > lv3 = True
        print($"{ด่านปัจจุบัน} >= {ด่านสูงสุดที่เคยเล่น}");
        if(ด่านปัจจุบัน >= ด่านสูงสุดที่เคยเล่น)
        {
            //ถือว่าเป็นครั้งแรก
            print("First time");
            firstReward();
        }
        //Test case : lv4 == lv4 = false, lv4 < lv6 = false
        else
        {
            print("Normal reward");
            lastReward();
        }
        PlayerPrefs.SetInt("Unlock", levelUp);
    }
    //Update คำนวณคณิต, เช็คตลอด กดป่ม WASD คลกบลาๆ
    //FixedUpdate ก็ตลอดแต่ฟิสิก เช่นเดิน
    //LateUpdate เหมาะสำหรับกราฟฟิค UI, Animator
}
