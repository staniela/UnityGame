using UnityEngine;

public class WeaponCollect : MonoBehaviour
{
    [SerializeField] int rotateSpeed = 1;
    [SerializeField] GameObject spinningAxe;
    [SerializeField] GameObject handAxe;
    void Start()
    {

    }

  
    void Update()
    {
        transform.Rotate(0, rotateSpeed, 0, Space.World);
    }

    void OnTriggerEnter(Collider other)
    {
        this.gameObject.GetComponent<BoxCollider>().enabled = false;
        spinningAxe.SetActive(false);
        handAxe.SetActive(true);
    }
}
