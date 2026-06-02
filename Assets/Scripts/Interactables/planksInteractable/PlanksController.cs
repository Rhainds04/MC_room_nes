using UnityEngine;

public class PlanksController : MonoBehaviour
{
    private new Collider collider;
    private int totalPlanks;
    private int fallenPlanks = 0;

    void Start()
    {
        collider = GetComponent<Collider>();
        totalPlanks = GetComponentsInChildren<WoodPlank>().Length;
    }

    public void OnPlankFallen()
    {
        fallenPlanks++;

        if (fallenPlanks >= totalPlanks)
        {
            collider.enabled = false;
        }
    }
}
