using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class IceCube : MonoBehaviour
{
    public static IceCube instance;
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

    public void OnTriggerEnter(Collider other)
    {
        StartCoroutine(SetBoolIceCube());
    }

    public IEnumerator SetBoolIceCube()
    {
        isIceCube = true;

        //gameObject.transform.Translate(Vector3.forward * 5f * Time.deltaTime);

        yield return new WaitForSeconds(5);

        isIceCube = false;

        Destroy(gameObject);
    }
}
