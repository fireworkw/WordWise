using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class row : MonoBehaviour
{
    public tile[] tiles{get;private set; }
    private void Awake()
    {
        tiles= GetComponentsInChildren<tile>();
    }
}
