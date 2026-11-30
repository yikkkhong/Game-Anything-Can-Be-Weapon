using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ItemPickUp : Interactabke
{
    public Item item;   // Item to put in the inventory if picked up

    // When the player interacts with the item
    public override void Interact()
    {
        base.Interact();

        PickUp();
    }

    // Pick up the item
    void PickUp()
    {
        Debug.Log("picking up " + item.name);

        if (Inventory.instance != null)
        {
            //Add to inventory
            bool wasPickUp = Inventory.instance.Add(item);

            if (wasPickUp)
            {
                Destroy(gameObject);
                //PhotonView.RPC(item.ToString(), RpcTarget.All);
            }
        }
        else
        {
            Debug.Log("Inventory.instance is null!");
        }
    }
}

/*
using Photon.Pun;
using UnityEngine;

public class ItemPickUp : Interactabke
{
    public Item item;   // Item to put in the inventory if picked up
    private PhotonView photonView;

    private void Start()
    {
        // Get the PhotonView component attached to this GameObject
        photonView = GetComponent<PhotonView>();
    }

    // When the player interacts with the item
    public override void Interact()
    {
        base.Interact();

        if (photonView.IsMine)
        {
            PickUp();
        }
    }

    // Pick up the item
    void PickUp()
    {
        if (Inventory.instance != null)
        {
            // Add to inventory
            bool wasPickUp = Inventory.instance.Add(item);

            if (wasPickUp)
            {
                // Notify all clients to destroy the item
                photonView.RPC("DestroyItem", RpcTarget.All);
            }
        }
        else
        {
            Debug.Log("Inventory.instance is null!");
        }
    }

    [PunRPC]
    void DestroyItem()
    {
        Debug.Log("Destroying item " + item.name);
        Destroy(gameObject);
    }
}
*/