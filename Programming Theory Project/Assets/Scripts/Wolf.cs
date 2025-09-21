using UnityEngine;

//Inheritance
public class Wolf : Target
{
    [SerializeField] private int lifePenalty = 1;
    public ParticleSystem explosionParticle;
    public override void OnHit()
    {
        MainManager.Instance.LoseLife(lifePenalty);
        MainManager.Instance.AddWolf();
        Destroy(gameObject);
        Instantiate(explosionParticle, transform.position, explosionParticle.transform.rotation);
    }
}
