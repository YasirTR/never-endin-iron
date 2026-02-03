using System.Collections;
using Unity.VisualScripting;
using UnityEngine;

public class FireAreaScript : MonoBehaviour
{
    public float time,damage;

    void Start()
    {
        
    }
    private void OnDisable()
    {
        gameObject.GetComponent<BoxCollider>().isTrigger = true;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    private void OnTriggerEnter(Collider other)
    {
     
        if (other.CompareTag("Enemy"))
        {
           
            other.GetComponent<Enemy_Controller>().TakeDamage(damage, 1,false);
        }
    }
    private void OnEnable()
    {
        StartCoroutine(wait());
    }
    IEnumerator wait()
    {
        yield return new WaitForSeconds(time);
        gameObject.SetActive(false);

    }
}
