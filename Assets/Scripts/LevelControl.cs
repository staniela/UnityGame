using System.Collections;
using UnityEngine;

public class LevelControl : MonoBehaviour
{

    [SerializeField] GameObject weaponCollect;
    [SerializeField] GameObject fadeIn;
    void Start()
    {
        StartCoroutine(LevelStart());
    }

    IEnumerator LevelStart()
    {
        yield return new WaitForSeconds(2);
        fadeIn.SetActive(false);
        yield return new WaitForSeconds(3);
        weaponCollect.GetComponent<WeaponCollect>().enabled = false;
    }


}


