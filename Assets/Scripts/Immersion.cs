using UnityEngine;
using System.Collections;


public class Immersion : MonoBehaviour
{
    [SerializeField] GameObject footstepSound;
    [SerializeField] GameObject handAxe;
    [SerializeField] bool isAttacking;
    [SerializeField] bool preventCo;
    [SerializeField] AudioSource attack01;
    [SerializeField] AudioSource attack02;
    [SerializeField] AudioSource attack03;
    [SerializeField] int generateAttack;

    void Update()
    {
        if (Input.GetKey(KeyCode.E))
        {
            isAttacking = true;
        }
        if (isAttacking == true && preventCo == false)
        {
            preventCo = true;
            StartCoroutine(AxeAttack());
        }
        else
        {
            if (Input.GetKey(KeyCode.W))
            {
                handAxe.GetComponent<Animator>().Play("WalkAxe");
                footstepSound.SetActive(true);
            }
            if (Input.GetKeyUp(KeyCode.W))
            {
                handAxe.GetComponent<Animator>().Play("IdleAxe");
                footstepSound.SetActive(false);
            }
        }
    }
    IEnumerator AxeAttack()
    {
        handAxe.GetComponent<Animator>().Play("AxeAttack");
        generateAttack = Random.Range(1, 4);
        if (generateAttack == 1)
        {
            attack01.Play();
        }
        if (generateAttack == 2)
        {
            attack02.Play();
        }
        if (generateAttack == 3)
        {
            attack03.Play();
        }
        yield return new WaitForSeconds(0.5f);
        isAttacking = false;
        preventCo = false;
        handAxe.GetComponent<Animator>().Play("IdleAxe");
    }
}
