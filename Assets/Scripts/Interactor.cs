using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;
using TMPro;

// Va en la cámara del jugador.
// Lanza un rayo hacia delante para saber qué obra se está mirando.
public class Interactor : MonoBehaviour
{
    public float distancia = 3f;   // metros a los que se puede activar una obra
    public Image reticula;
    public GameObject aviso;
    public TMP_Text textoAviso;
    public FichaObra ficha;
    public ContadorObras contador;
    private ObraActivable obraMirada;

    void Update()
    {
        ObraActivable obra = BuscarObra();

        // Solo cambia el resaltado cuando se pasa a mirar otra cosa
        if (obra != obraMirada)
        {
            if (obraMirada != null) obraMirada.Resaltar(false);
            if (obra != null) obra.Resaltar(true);
            obraMirada = obra;
            reticula.color = obra != null ? new Color(1f, 0.5f, 0f) : Color.white;
            reticula.transform.localScale = Vector3.one * (obra != null ? 2f : 1f);
        }

        if (obraMirada != null && Keyboard.current != null
            && Keyboard.current.eKey.wasPressedThisFrame)
        {
            obraMirada.Alternar();
            contador.Actualizar();
        }
        aviso.SetActive(obraMirada != null);
        if (obraMirada != null)
            textoAviso.text = obraMirada.Activada ? "E: cerrar" : "E: activar";
        
        bool hayFicha = obraMirada != null && obraMirada.Activada;
        ficha.Mostrar(hayFicha ? obraMirada : null);
    }

    ObraActivable BuscarObra()
    {
        // El rayo choca con el Marco o el Lienzo; el script está en su objeto padre
        if (Physics.Raycast(transform.position, transform.forward, out RaycastHit golpe, distancia, Physics.DefaultRaycastLayers, QueryTriggerInteraction.Ignore))
            return golpe.collider.GetComponentInParent<ObraActivable>();

        return null;
    }
}
