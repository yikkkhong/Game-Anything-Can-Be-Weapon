using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Snow : MonoBehaviour
{
    public static Snow instance;
    public GameObject player;

    void Awake()
    {
        instance = this;
    }

    public bool isSnow = false;
    public bool isIceCube = false;
    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void OnTriggerStay(Collider other)
    {
        /*        CharacterStats stats = other.GetComponent<CharacterStats>();
                PlayerCombat playerCombat = player.GetComponent<PlayerCombat>();

                if (playerCombat != null)
                {
                    playerCombat.AttackSnow(stats);
                }*/

        StartCoroutine(SetBoolSnow());

    }

    public IEnumerator SetBoolSnow()
    {
        isSnow = true;

        yield return new WaitForSeconds(8);

        isSnow = false;

        Destroy(gameObject);
    }
}
