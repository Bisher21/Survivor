using UnityEngine;

public class DestroyAnimation : MonoBehaviour
{
    [SerializeField]
    private Animator anim;

    // Update is called once per frame
    void Start()
    {
       Destroy( gameObject,anim.GetCurrentAnimatorStateInfo(0).length);
    }
}
