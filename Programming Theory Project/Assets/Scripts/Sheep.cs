using UnityEngine;

//Inheritance
public class Sheep : Target
{
    public ParticleSystem explosionParticle;
    public override void OnHit()
    {
        MainManager.Instance.AddScore(scoreValue);
        MainManager.Instance.AddSheep();
        //TODO: Play VFX/SFX
        Destroy(gameObject);
        Instantiate(explosionParticle, transform.position, explosionParticle.transform.rotation);
    }
    public override void OnHit(int comboMultiplier)
    {
        MainManager.Instance.AddScore(scoreValue * comboMultiplier);
        MainManager.Instance.AddSheep();
        Destroy(gameObject);
    }
}
