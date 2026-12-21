using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AmmoIndicatorScript : MonoBehaviour
{
    public Material defaultAmmo, lowAmmo;
    public AssaultRifleScript weapon;
    public GameObject indicator;

    private int fullAmmoReference;
    private bool lockout = false;
    private float halfPercent = 50f;
    // Start is called before the first frame update
    void Start()
    {
        StartCoroutine(InitializeDelay());
    }

    // Update is called once per frame
    void Update()
    {
        if(!lockout)
        {
            if (weapon.firing)
            {
                if (weapon.currentAmmo < halfPercent)
                {
                    indicator.GetComponent<MeshRenderer>().material = lowAmmo;
                    lockout = true;
                }
            }
        }
        
        else
        {
            if(weapon.currentAmmo >= weapon.ammoSize)
            {
                indicator.GetComponent<MeshRenderer>().material = defaultAmmo;
                lockout = false;
            }
        }
    }

    IEnumerator InitializeDelay()
    {
        yield return null;
        fullAmmoReference = weapon.ammoSize;

        halfPercent /= 100;
        halfPercent *= fullAmmoReference;
        halfPercent = Mathf.Round(halfPercent);
    }
}
