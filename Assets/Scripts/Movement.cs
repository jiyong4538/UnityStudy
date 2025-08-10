using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class MoveMent : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 6;
    public float gravity;

    public float MoveSpeed
    {
        get => moveSpeed;
        set => moveSpeed = Mathf.Max(0, value);
    }

    private Vector3 moveForce;

    private CharacterController cc;
    public Animator animator;

    public float AnimatorSpeed
    {
        get => animator.GetFloat("moveSpeed");
        set => animator.SetFloat("moveSpeed", value);
    }

    void Awake()
    {
        cc = GetComponent<CharacterController>();
    }

    void Update()
    {
        if (cc.isGrounded == false)
        {
            moveForce.y += gravity * Time.deltaTime;
        }

        cc.Move(moveForce * Time.deltaTime);
    }

    public void MoveTo(Vector3 dir)
    {
        if (dir.x != 0 || dir.z != 0)
        {
            
            AnimatorSpeed = 1;
        }
        else
        {
           
            AnimatorSpeed = 0;
        }

        dir = transform.rotation * new Vector3(dir.x, 0, dir.z);
        moveForce = new Vector3(dir.x * moveSpeed, moveForce.y, dir.z * moveSpeed);
    }
}
