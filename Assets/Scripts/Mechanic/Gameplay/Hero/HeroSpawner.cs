using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HeroSpawner : MonoBehaviour
{
    public int selectCardId;
    public Transform spawnPoint;
    public void VirtualPickCard(HeroData card)
    {
        card.SpawnHero(spawnPoint);
    }
}
