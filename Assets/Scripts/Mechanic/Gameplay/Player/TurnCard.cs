using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TurnCard : MonoBehaviour
{
    [SerializeField] private int giveAway = 10;
    [SerializeField] private float startDelay = 0.5f;
    [SerializeField] private float drawCardDelay = 0.1f;
    public GameObject newcard;
    public Transform Hand;

    [Header("Player's Team")]
    public Transform teamContainer;
    public FrameWithIcon showTeamPrefab;

    void Start()
    {
        //ดึงข้อมูล 
        if (EquipmentManager.Instance != null)
        {
            //ดึงข้อมูลไง เอาไว้ใช้อะไรก็ได้ 
            teamCards = EquipmentManager.Instance.GetData();


            //เอาข้อมูลมาเสกทีมให้โชว์เฉยๆ
            for (int i = 0; i < teamCards.Length; i++)
            {
                var hero = Instantiate(showTeamPrefab, teamContainer);
                hero.SetIcon(teamCards[i].icon);
            }
        }

        //แจกการ์ด
        StartCoroutine(GiveAwayCards());

        //ทำให้การ์ดลากได้ (เกมเริ่ม)
        DrageHero.IsGameplay = true;
    }

    private void OnDestroy()
    {
        DrageHero.IsGameplay = false;
    }

    public void InstantiateNewcrad()
    {
        var deck = Values.Instance;
        if (deck.maxcard < 10)
        {
            if (deck.money >= 50)
            {
                SpawnCard();
                deck.maxcard += 1;
                deck.money -= 50;
            }
        }
    }

    //แจกการ์ดเริ่มต้นเกม
    IEnumerator GiveAwayCards()
    {
        yield return new WaitForSeconds(startDelay);
        for (int i = 0; i< giveAway; i++)
        {
            
            yield return new WaitForSeconds(drawCardDelay);
            SpawnCard();
        }
    }

    private HeroData[] teamCards;

    private void SpawnCard()
    {
        GameObject card = Instantiate(newcard, Hand);
        if(card.TryGetComponent(out ThisCard card2))
        {
            //สุ่มการ์ดจากข้อมูลทีม 
            var randomCard = teamCards[Random.Range(0, teamCards.Length)];
            card2.SetData(randomCard); 
        }
    }

}
