using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class Interactabke : MonoBehaviour
{
    public float radius = 3f;
    public GameObject interact;
    public Image F_key;
    //public Image item_show;
    //public TextMeshProUGUI item_text;
    //   public Image this_item;
    // public TextMeshProUGUI this_text;

    public bool isInRange = false;
    public bool isInRangeTalk = false;

    public virtual void Interact()
    {
        //Debug.Log("Interacting with ");
    }

    public virtual void Talk()
    {

    }

    // Start is called before the first frame update
    void Start()
    {
        interact.SetActive(false);
    }

    // Update is called once per frame
    void Update()
    {
        if(isInRange == true)
        {
                interact.SetActive(false);
                Interact();
        }

        if(isInRangeTalk == true)
        {
            interact.SetActive(false);
            Talk();
        }
    }

    public void OnDrawGizmos()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, radius);
    }

    /*   public void OnTriggerEnter(Collider other)
       {
           if (other.gameObject.name == "Player")
           {
               if (Input.GetKeyDown(KeyCode.F))  //|| Input.GetKeyDown(KeyCode.Mouse0))
               {
                   isInRange = true;
               }

               //if (view.IsMine)
               //{
               interact.SetActive(true);
               //  }
               //    else
               //{
               //  interact.SetActive(false );
               //}

               if (gameObject.name == "small enemy")
               {
                   Interact();
                   Debug.Log("This game object is small enemy");
               }
               else
                   Debug.Log("Its not small enemy");
           }
       }*/

/*    public void OnTriggerEnter(Collider other)
    {
        if(other.gameObject.name == "Player")
        {
            if(Input.GetKeyDown(KeyCode.F))
            {
                isInRangeTalk = true;
            }
        }
    }*/

    public void OnTriggerStay(Collider other)
    {
        if (other.gameObject.name == "Player")
        {
            if (Input.GetKeyDown(KeyCode.F))  //|| Input.GetKeyDown(KeyCode.Mouse0))
            {
                isInRange = true;
                isInRangeTalk = true;
            }

            //if (view.IsMine)
            //{
                interact.SetActive(true);
            //  }
            //    else
            //{
            //  interact.SetActive(false );
            //}

            if (gameObject.name == "small enemy111" || gameObject.name == "Big boss weak111")
            {
                if (Input.GetMouseButtonDown(0))
                {
                    isInRange = true;
                    Debug.Log("attacking enemy2");
                }

                Debug.Log("This game object is small enemy");
            }
            else
                Debug.Log("Its not small enemy");
        }
    }

    public void OnTriggerExit(Collider other)
    {
        if (other.gameObject.name == "Player")
        {
            interact.SetActive(false);
            isInRange = false;
            isInRangeTalk = false;

        }
    }


}
