using UnityEngine;
using TMPro;

// Va en Interfaz. Rellena y muestra la ficha de una obra.
public class FichaObra : MonoBehaviour
{
    public GameObject panel;
    public TMP_Text titulo;
    public TMP_Text autor;
    public TMP_Text descripcion;

    // Si recibe null, no hay obra que enseñar y oculta el panel
    public void Mostrar(ObraActivable obra)
    {
        panel.SetActive(obra != null);
        if (obra == null) return;

        titulo.text = obra.titulo;
        autor.text = obra.autor;
        descripcion.text = obra.descripcion;
    }
}