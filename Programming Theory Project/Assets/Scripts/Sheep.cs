using UnityEngine;

//Inheritance
public class Sheep : Target
{
    public ParticleSystem explosionParticleOne;
    public ParticleSystem explosionParticleCombo;
    public override void OnHit()
    {
        MainManager.Instance.AddSheep(scoreValue);
        //TODO: Play VFX/SFX
        Destroy(gameObject);
        Instantiate(explosionParticleOne, transform.position, explosionParticleOne.transform.rotation);
    }
    public override void OnHit(int comboMultiplier)
    {
        MainManager.Instance.AddSheep(scoreValue * comboMultiplier);
        Instantiate(explosionParticleCombo, transform.position, explosionParticleCombo.transform.rotation);
        Destroy(gameObject);
    }
}
