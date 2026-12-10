using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class VisualHitbox : MonoBehaviour
{
    [SerializeField] private Color color = Color.red;
    private Vector3 box = new Vector3(1, 1, 0);
    private void OnDrawGizmos()
    {
        Gizmos.color = color;
        Gizmos.DrawCube(transform.position, box);
    }
}
