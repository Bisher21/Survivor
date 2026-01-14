using UnityEngine;
using System.Collections.Generic;
using Unity.VisualScripting.Antlr3.Runtime.Misc;
public class AreaWeaponPrefab : MonoBehaviour
{
   public AreaWeapon weapon;
    private Vector3 targetSize;
    private float timer;
    public List<Enemy> enemiesInArea;
    private float counter;
    void Start()
    {
        weapon = GameObject.Find("Area Weapon").GetComponent<AreaWeapon>();
       
        timer =weapon.stats[weapon.weaponLevel].duration;
        targetSize = Vector3.one* weapon.stats[weapon.weaponLevel].range;
        transform.localScale = Vector3.zero;
        AudioManager.Instance.playModifiedSound(AudioManager.Instance.AreaWeaponGrowing);
    }

   
    void Update()
    {
        //growing up 
        transform.localScale = Vector3.MoveTowards(transform.localScale, targetSize
            , Time.deltaTime*5);
        //shrinking
        timer-= Time.deltaTime;
        if(timer <= 0)
        {
            targetSize = Vector3.zero;
            
            if (transform.localScale.x == 0f)
            {
                Destroy(gameObject);
                AudioManager.Instance.playModifiedSound(AudioManager.Instance.AreaWeaponShrinking);


            }
        }

        counter -= Time.deltaTime;
        if (counter <= 0)
        {
            counter = weapon.stats[weapon.weaponLevel].speed;
            for (int i = 0; i < enemiesInArea.Count; i++) {
                enemiesInArea[i].TakeDamage(weapon.stats[weapon.weaponLevel].damage);
            }
        }
    }
    

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Enemy"))
        {
            enemiesInArea.Add(collision.GetComponent<Enemy>());
        }


    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Enemy"))
        {
            enemiesInArea.Remove(collision.GetComponent<Enemy>());
        }
    }
}
