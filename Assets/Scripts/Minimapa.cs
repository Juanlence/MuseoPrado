using UnityEngine;

// Va en el objeto Minimapa. Coloca la flecha según dónde está el jugador.
public class Minimapa : MonoBehaviour
{
    public Transform jugador;
    public RectTransform flecha;
    public float escala = 6f;    // unidades de interfaz por cada metro
    public float margen = 1f;    // metros de borde que tiene la imagen

    void Update()
    {
        // X y Z del museo pasan a ser X e Y del mapa
        float x = (jugador.position.x + margen) * escala;
        float y = (jugador.position.z + margen) * escala;
        flecha.anchoredPosition = new Vector2(x, y);

        // La flecha gira igual que el jugador, pero en la interfaz el sentido es el contrario
        flecha.localRotation = Quaternion.Euler(0f, 0f, -jugador.eulerAngles.y);
    }
}