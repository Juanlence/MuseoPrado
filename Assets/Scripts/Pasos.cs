using UnityEngine;

// Va en el Jugador. Suena un paso cada cierta distancia recorrida.
public class Pasos : MonoBehaviour
{
    public AudioSource altavoz;
    public AudioClip[] sonidos;
    public float zancadaAndar = 1.6f;     // metros entre un paso y el siguiente
    public float zancadaCorrer = 2.4f;

    private CharacterController controlador;
    private float recorrido;

    void Start()
    {
        controlador = GetComponent<CharacterController>();
    }

    void Update()
    {
        // Velocidad real: si choca con una pared es casi 0 y no suena nada
        Vector3 v = controlador.velocity;
        float velocidad = new Vector2(v.x, v.z).magnitude;

        if (velocidad < 0.5f)
        {
            recorrido = 0f;
            return;
        }

        recorrido += velocidad * Time.deltaTime;
        float zancada = velocidad > 4f ? zancadaCorrer : zancadaAndar;

        if (recorrido >= zancada)
        {
            recorrido = 0f;
            // Sonido y tono al azar para que no se repita siempre igual
            altavoz.pitch = Random.Range(0.92f, 1.08f);
            altavoz.PlayOneShot(sonidos[Random.Range(0, sonidos.Length)]);
        }
    }
}
