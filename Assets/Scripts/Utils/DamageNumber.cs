using UnityEngine;
using TMPro;
public class DamageNumber : MonoBehaviour
{

    [SerializeField] private TMP_Text damageNumberTxt;

    private float floatingSpeed;
   
    void Start()
    {
        floatingSpeed = Random.Range(0.1f, 1.3f);
        Destroy(gameObject,1);
    }

    
    void Update()
    {
        transform.position += Vector3.up * Time.deltaTime * floatingSpeed;
        
    }

    public void SetValue(int value)
    {
        damageNumberTxt.text= value.ToString();
    }
}
