using UnityEngine;

public class EnemySelection: MonoBehaviour
{
    public Camera mCam;
    private GameObject selectE;

    void Start()
    {
        mCam = Camera.main;
    }

    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            Ray ray = mCam.ScreenPointToRay(Input.mousePosition);
            RaycastHit hit;

            if (Physics.Raycast(ray, out hit))
            {
                if (hit.collider.CompareTag("Enemy"))
                {
                    if (selectE != null)
                    {
                        Transform firstobje = selectE.transform.Find("OkObj"); 
                        firstobje.gameObject.SetActive(false);
                    }
                    
                    selectE = hit.collider.gameObject;
                    
                    Transform newobje = selectE.transform.Find("OkObj");
                    newobje.gameObject.SetActive(true);

                    Debug.Log("Seçilen düşman: " + selectE.name);
                }
            }
        }
    }
}

