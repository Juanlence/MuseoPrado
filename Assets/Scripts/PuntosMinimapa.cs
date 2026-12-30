using UnityEngine;
using UnityEngine.UI;

// Va en el objeto Minimapa. Crea un punto por cada obra y lo enciende al visitarla.
public class PuntosMinimapa : MonoBehaviour
{
    public Transform obras;          // el objeto que contiene todos los cuadros
    public Image puntoPrefab;
    public Color colorPendiente = new Color(0.2f, 0.2f, 0.2f);
    public Color colorVisitada = new Color(1f, 0.85f, 0.1f);

    private ObraActivable[] lista;
    private Image[] puntos;
    private float finParpadeo;       // momento en el que dejan de parpadear

    void Start()
    {
        // La escala y el margen se leen del Minimapa para no tenerlos repetidos
        Minimapa mapa = GetComponent<Minimapa>();
        lista = obras.GetComponentsInChildren<ObraActivable>();
        puntos = new Image[lista.Length];

        for (int i = 0; i < lista.Length; i++)
        {
            // 0.8 m por delante del cuadro, para que el punto no pise la pared
            Vector3 sitio = lista[i].transform.position + lista[i].transform.forward * 0.8f;

            puntos[i] = Instantiate(puntoPrefab, transform);
            puntos[i].rectTransform.anchoredPosition =
                new Vector2(sitio.x + mapa.margen, sitio.z + mapa.margen) * mapa.escala;
            puntos[i].transform.SetAsFirstSibling();   // debajo de la flecha
        }
    }

    public void Parpadear(float segundos)
    {
        finParpadeo = Time.time + segundos;
    }

    void Update()
    {
        // Sube y baja suavemente entre 0 y 1, algo más de una vez por segundo
        bool parpadeando = Time.time < finParpadeo;
        float pulso = parpadeando ? Mathf.PingPong(Time.time * 2.5f, 1f) : 0f;

        for (int i = 0; i < lista.Length; i++)
        {
            bool visitada = lista[i].Visitada;
            Color color = visitada ? colorVisitada : colorPendiente;
            float tamano = visitada ? 1.3f : 1f;

            puntos[i].color = Color.Lerp(color, Color.white, pulso);
            puntos[i].transform.localScale = Vector3.one * (tamano + 0.7f * pulso);
        }
    }
}
