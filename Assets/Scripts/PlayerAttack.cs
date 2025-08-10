using UnityEngine;

public class PlayerAttack : MonoBehaviour
{
    
    public float attackDamage = 10f;
    public Animator animator;


    void Start()
    {
        if (animator == null)
            animator = GetComponent<Animator>();
    }

    
    void Update()
    {
        HandleAttackInput();
    }

    float cooldown=0;
    float term = 1f;

    void HandleAttackInput()
    {
        Debug.Log("예시 테스트");
        cooldown += Time.deltaTime;
        if(cooldown>term)
        {
            if (Input.GetKeyDown(KeyCode.Space))
            {
                animator.SetTrigger("Attack");
                cooldown = 0f;
            }
        }
    }
}
