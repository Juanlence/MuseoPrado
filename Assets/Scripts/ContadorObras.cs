using UnityEngine;
using TMPro;

// Va en Interfaz. Cuenta las obras visitadas.
public class ContadorObras : MonoBehaviour
{
    public Transform obras;      // el objeto que contiene todos los cuadros
    public TMP_Text texto;
    public VisitaCompletada final;

    private ObraActivable[] lista;
    private bool celebrada;      // para celebrarlo solo una vez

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

        bool completa = visitadas == lista.Length;
        texto.text = completa
            ? "¡Visita completa!"
            : "Obras: " + visitadas + "/" + lista.Length;

        if (completa && !celebrada)
        {
            celebrada = true;
            final.Celebrar();
        }
    }
}
