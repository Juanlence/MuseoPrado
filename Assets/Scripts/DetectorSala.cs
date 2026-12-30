using UnityEngine;
using TMPro;

// Va en Jugador. Avisa a la interfaz al entrar en una sala.
public class DetectorSala : MonoBehaviour
{
    public TMP_Text textoSala;

    // Unity lo llama solo cuando el jugador entra en un trigger
    void OnTriggerEnter(Collider otro)
    {
        if (otro.TryGetComponent(out ZonaSala zona))
            textoSala.text = "Sala " + zona.numero + "\n" + zona.escuela;
    }
}