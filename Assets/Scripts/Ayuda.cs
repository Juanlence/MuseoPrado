using UnityEngine;
using UnityEngine.InputSystem;

// Va en Interfaz. Muestra los controles al empezar y al pulsar H.
public class Ayuda : MonoBehaviour
{
    public GameObject panel;

    void Start()
    {
        panel.SetActive(true);
    }

    void Update()
    {
        // El mismo clic que captura el ratón cierra la ayuda
        if (panel.activeSelf && Mouse.current != null
            && Mouse.current.leftButton.wasPressedThisFrame)
            panel.SetActive(false);

        if (Keyboard.current != null && Keyboard.current.hKey.wasPressedThisFrame)
            panel.SetActive(!panel.activeSelf);
    }
}