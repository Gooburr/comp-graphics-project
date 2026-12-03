using UnityEngine;
using UnityEngine.Rendering.Universal;

public class Footprint : MonoBehaviour
{
    private float currentFade = 1;
    public float fadeSpeed;

    public DecalProjector projector;


    private void Update()
    {
        currentFade -= Time.deltaTime*fadeSpeed;

        projector.fadeFactor = currentFade;

        if( currentFade >= 1)
        {
            Destroy(gameObject);
        }        
    }

}
