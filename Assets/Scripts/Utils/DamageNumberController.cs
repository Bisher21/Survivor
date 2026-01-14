using UnityEngine;

public class DamageNumberController : MonoBehaviour
{
    public DamageNumber prefab;
    public static DamageNumberController instance;


    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(this);
        }
        else
        {
            instance = this;
        }

    }


    public void CreateNumber(float value,Vector3 pos)
    {
       DamageNumber damagenum= Instantiate(prefab, pos, transform.rotation, transform);

        damagenum.SetValue(Mathf.RoundToInt(value));
    }
}
