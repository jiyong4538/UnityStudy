using JetBrains.Annotations;
using System;
using Unity.VisualScripting;
using UnityEngine;

public class Weapon : MonoBehaviour
{
    public int weaponDamage = 10;

    private void OnTriggerEnter(Collider other)
    {
        Debug.Log("OnCollisionEnter");

        if (other.gameObject.tag == "Monster")
        {
            Debug.Log("monster");
            other.GetComponent<Monster>().ReceiveHit(weaponDamage);
        }
    }
}
