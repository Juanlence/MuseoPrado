using System.Collections;
using UnityEngine;

// Va en Interfaz. Celebra que se han visitado todas las obras:
// mensaje grande que se difumina, puntos del mapa parpadeando y un sonido.
public class VisitaCompletada : MonoBehaviour
{
    public CanvasGroup mensaje;      // su Alpha va de 0 (invisible) a 1 (visible)
    public PuntosMinimapa puntos;
    public AudioSource altavoz;
    public AudioClip sonido;

    [Header("Tiempos en segundos")]
    public float retraso = 0.8f;     // deja terminar el sonido de activar la obra
    public float aparecer = 0.5f;
    public float visible = 4f;
    public float difuminar = 2f;

    void Start()
    {
        mensaje.alpha = 0f;
    }

    // Para probarlo en Play sin recorrer el museo: tres puntos del componente
    [ContextMenu("Probar celebración")]
    public void Celebrar()
    {
        StopAllCoroutines();
        StartCoroutine(Secuencia());
    }

    // Una corrutina puede esperar entre un paso y otro sin parar el juego
    IEnumerator Secuencia()
    {
        yield return new WaitForSeconds(retraso);

        altavoz.PlayOneShot(sonido);
        puntos.Parpadear(aparecer + visible + difuminar);

        yield return CambiarAlpha(0f, 1f, aparecer);
        yield return new WaitForSeconds(visible);
        yield return CambiarAlpha(1f, 0f, difuminar);
    }

    IEnumerator CambiarAlpha(float desde, float hasta, float duracion)
    {
        for (float t = 0f; t < duracion; t += Time.deltaTime)
        {
            mensaje.alpha = Mathf.Lerp(desde, hasta, t / duracion);
            yield return null;       // sigue en el fotograma siguiente
        }
        mensaje.alpha = hasta;
    }
}
