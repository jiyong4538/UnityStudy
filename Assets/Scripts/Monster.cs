using System;
using System.Collections;
using UnityEngine;


// 플레이어 - 공격 

// 적 hp 맞아야되고

// 0되면 끝나는 처리 


public class Monster : MonoBehaviour
{
    public Animator animator;

    public int HP = 100;

    bool ishitting;

    public void ReceiveHit(int damage)
    {
        if (ishitting) return;



        HP -= damage;
        ishitting = true;
        Debug.Log($"hp = {HP}");
        animator.SetTrigger("Damage");
        StartCoroutine(AttackCoroutine());

        if (HP <= 0)
        {
            Die();
        }

    }

    public IEnumerator AttackCoroutine()
    {
        yield return new WaitForSeconds(1f);
        ishitting = false;
    }

    private void Die()
    {
        Debug.Log("Die()");
        animator.SetTrigger("Death");
        
    }
}
