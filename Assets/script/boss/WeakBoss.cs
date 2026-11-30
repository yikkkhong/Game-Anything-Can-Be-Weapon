using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WeakBoss : MonoBehaviour
{
    public static WeakBoss instance;

    void Awake()
    {
        instance = this;
    }

    public bool isWeakBossDead = false;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if(isWeakBossDead)
        {

        }
    }
}
