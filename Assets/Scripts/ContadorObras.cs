using UnityEngine;
using TMPro;

// Va en Interfaz. Cuenta las obras visitadas.
public class ContadorObras : MonoBehaviour
{
    public Transform obras;      // el objeto que contiene todos los cuadros
    public TMP_Text texto;

    private ObraActivable[] lista;

    void Start()
    {
        lista = obras.GetComponentsInChildren<ObraActivable>();
        Actualizar();
    }

    public void Actualizar()
    {
        int visitadas = 0;
        foreach (ObraActivable obra in lista)
            if (obra.Visitada) visitadas++;

        texto.text = visitadas == lista.Length
            ? "¡Visita completa!"
            : "Obras: " + visitadas + "/" + lista.Length;
    }
}