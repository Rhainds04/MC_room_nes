using UnityEngine;

public class ParticleBlocker : MonoBehaviour
{
    [SerializeField] private ParticleSystem particleSystem;
    private Collider blockerCollider;

    void Start()
    {
        blockerCollider = GetComponent<Collider>();
    }

    public void SetParticleSystem(ParticleSystem ps)
    {
        particleSystem = ps;

        var trigger = particleSystem.trigger;
        trigger.enabled = true;
        trigger.inside = ParticleSystemOverlapAction.Kill;
        trigger.SetCollider(0, blockerCollider);
    }
}