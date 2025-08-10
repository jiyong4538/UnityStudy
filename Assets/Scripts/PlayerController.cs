using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerController : MonoBehaviour
{
   
   private MoveMent moveMent;
   private Characterspin charterspin;
    void Start()
    {
        moveMent = GetComponent<MoveMent>();
        charterspin = GetComponent<Characterspin>();
        
        Cursor.visible = false;
        Cursor.lockState = CursorLockMode.Locked;
    }

    
    
    void Update()
    {
        UpdateMove();
        
    }

    private void UpdateMove()
    {
        float x = Input.GetAxisRaw("Horizontal");
        float z = Input.GetAxisRaw("Vertical");

        moveMent.MoveTo(new Vector3(x, 0, z));
    }

    private void OnControllerColliderHit(ControllerColliderHit hit)
    {
        if (hit.gameObject.CompareTag("Monster"))
        {
            SceneManager.LoadScene(1);
        }
    }



}
