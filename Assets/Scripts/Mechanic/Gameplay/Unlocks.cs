using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Unlocks : MonoBehaviour
{
    public GameObject dunge;
    public GameObject arena;

    void Update()
    {
        if (DBManager.levels == 5)
        {
            Destroy(dunge);
        }

        if (DBManager.levels == 10)
        {
            Destroy(arena);
        }
    }
}
