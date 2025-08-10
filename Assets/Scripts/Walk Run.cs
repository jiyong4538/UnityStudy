using UnityEngine;

public class WalkRun : MonoBehaviour
{
    [Header("Walk Run")]
    [SerializeField] private float walk = 10;
    [SerializeField] private float run = 20;

    public float Walk => walk;
    public float Run => run;
}
