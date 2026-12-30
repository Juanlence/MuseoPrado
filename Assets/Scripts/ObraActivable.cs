using UnityEngine;

// Va en el objeto raíz del prefab Cuadro_Activable.
// Guarda los datos de la obra y sabe resaltarse y activarse.
public class ObraActivable : MonoBehaviour
{
    [Header("Datos de la obra")]
    public string titulo = "Título";
    public string autor = "Autor";
    [TextArea] public string descripcion;

    [Header("Piezas del prefab")]
    public Renderer marco;
    public Light foco;

    [Header("Sonido")]
    public AudioSource altavoz;
    public AudioClip sonidoActivar;
    public AudioClip sonidoDesactivar;

    [Header("Materiales del marco")]
    public Material marcoNormal;
    public Material marcoResaltado;

    // Cualquiera puede leerlo, pero solo esta clase puede cambiarlo
    public bool Activada { get; private set; }
    public bool Visitada { get; private set; }

    void Start()
    {
        foco.enabled = false;   // todas las obras empiezan apagadas
        Resaltar(false);
    }

    public void Resaltar(bool resaltar)
    {
        marco.sharedMaterial = resaltar ? marcoResaltado : marcoNormal;
    }

    // Si está apagada la enciende, y si está encendida la apaga
    public void Alternar()
    {
        Activada = !Activada;
        if (Activada) Visitada = true;
        foco.enabled = Activada;
        altavoz.PlayOneShot(Activada ? sonidoActivar : sonidoDesactivar);
        Debug.Log((Activada ? "Activada: " : "Desactivada: ") + titulo);
    }
}
