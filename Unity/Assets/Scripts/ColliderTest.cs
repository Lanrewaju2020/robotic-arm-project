using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class ColliderTest : MonoBehaviour
{
    public int grab = 1;
    public GameObject anim;
    Collider Collidewith;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        anim.GetComponent<Animator>().speed = 0f;
    }

    // Update is called once per frame
    void Update()
    {
       if (grab == 1) 
       {
        StartCoroutine(TestCoroutine());
       }
       if (grab == 0)
       {
        ReleaseObj();
       }
    }
    private void ReleaseObj()
    {
        anim.GetComponent<Animator>().StartPlayback();
        anim.GetComponent<Animator>().speed = -1f;
        Collidewith.transform.parent = null;
        Collidewith.GetComponent<Rigidbody>().isKinematic = false;

    }
    private void OnTriggerEnter(Collider other)
    {
        Collidewith = other; 
        print(other);
    }

    IEnumerator TestCoroutine()
    {
        grab = 2;
        anim.GetComponent<Animator>().speed = 1f;
        yield return new WaitForSeconds(4f);
        anim.GetComponent<Animator>().speed = 0f;
        Collidewith.GetComponent<Rigidbody>().isKinematic = true;
        Collidewith.transform.parent = this.transform;
    }
    
}
