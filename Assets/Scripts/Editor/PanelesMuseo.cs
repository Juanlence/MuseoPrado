using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

// Forra las caras interiores de las paredes con paneles del color de cada sala.
// Lee las piezas de Museo_Generado y las ZonaSala, pero no las modifica.
// Se usa desde el menú "Museo", en la barra superior de Unity.
public static class PanelesMuseo
{
    const string NombreMuseo = "Museo_Generado";
    const string NombrePaneles = "Paneles";
    const string RutaMateriales = "Assets/Materials/";

    const float Grosor = 0.02f;
    const float MargenZona = 0.5f;   // cada zona se queda a 0,5 m del borde de su sala

    // Lo que hace falta saber para crear un panel
    public struct Panel
    {
        public string pieza;        // tipo de pieza que forra
        public ZonaSala sala;
        public string material;
        public Vector3 centro;
        public Vector3 normal;      // hacia dónde mira: siempre hacia dentro de la sala
        public Vector3 escala;      // ancho, alto y grosor
    }

    // ---------- 1. OPCIÓN DEL MENÚ ----------

    [MenuItem("Museo/3. Poner paneles de color")]
    static void Poner()
    {
        if (EditorApplication.isPlaying)
        {
            Debug.LogError("Sal del modo Play antes de poner los paneles.");
            return;
        }

        // Primero se calcula todo. Si algo falla, no se toca la escena.
        List<string> problemas = new List<string>();
        List<Panel> paneles = Calcular(problemas);
        if (problemas.Count > 0)
        {
            Debug.LogError("No se ha puesto ningún panel:\n- " + string.Join("\n- ", problemas));
            return;
        }

        Scene escena = SceneManager.GetActiveScene();

        // Borra los paneles de la vez anterior: así no se duplican
        GameObject anterior = BuscarRaiz(escena, NombrePaneles);
        if (anterior != null) Object.DestroyImmediate(anterior);

        Transform contenedor = new GameObject(NombrePaneles).transform;
        foreach (Panel panel in paneles) Crear(panel, contenedor);

        EditorSceneManager.MarkSceneDirty(escena);
        Debug.Log("Puestos " + paneles.Count + " paneles. Revísalos y guarda la escena con Ctrl+S.");
    }

    // ---------- 2. CÁLCULO: no toca la escena ----------

    public static List<Panel> Calcular(List<string> problemas)
    {
        List<Panel> paneles = new List<Panel>();
        GameObject museo = BuscarRaiz(SceneManager.GetActiveScene(), NombreMuseo);
        ZonaSala[] zonas = Object.FindObjectsByType<ZonaSala>(FindObjectsInactive.Exclude);

        if (museo == null) problemas.Add("No está " + NombreMuseo + ". Abre la escena Museo.");
        if (zonas.Length == 0) problemas.Add("No hay ninguna ZonaSala en la escena.");
        foreach (ZonaSala zona in zonas)
        {
            string material = NombreMaterial(zona.escuela);
            if (material == null)
                problemas.Add(zona.name + ": no hay color para la escuela «" + zona.escuela + "»");
            else if (CargarMaterial(material) == null)
                problemas.Add("Falta el material " + RutaMateriales + material + ".mat");
        }
        if (problemas.Count > 0) return paneles;

        foreach (Transform tipo in museo.transform)
        {
            // Suelo y techo no se forran
            bool esEsquina = tipo.name == "Esquina";
            if (!esEsquina && !tipo.name.StartsWith("Pared_")) continue;

            foreach (MeshRenderer cubo in tipo.GetComponentsInChildren<MeshRenderer>())
            {
                if (cubo.name == "Hoja" || cubo.name == "Cristal") continue;

                Transform t = cubo.transform;
                if (esEsquina)
                {
                    // Un pilar puede dar a varias salas: se miran sus cuatro lados,
                    // y cada lado se parte en dos mitades
                    MirarPilar(t, t.forward, t.right, t.lossyScale.z, t.lossyScale.x, zonas, paneles);
                    MirarPilar(t, -t.forward, t.right, t.lossyScale.z, t.lossyScale.x, zonas, paneles);
                    MirarPilar(t, t.right, t.forward, t.lossyScale.x, t.lossyScale.z, zonas, paneles);
                    MirarPilar(t, -t.right, t.forward, t.lossyScale.x, t.lossyScale.z, zonas, paneles);
                }
                else
                {
                    // Una pared tiene dos caras grandes: delante y detrás
                    MirarCara(tipo.name, t, t.position, t.forward, t.lossyScale.z, t.lossyScale.x, zonas, paneles);
                    MirarCara(tipo.name, t, t.position, -t.forward, t.lossyScale.z, t.lossyScale.x, zonas, paneles);
                }
            }
        }
        return paneles;
    }

    static void MirarPilar(Transform t, Vector3 normal, Vector3 lateral, float fondo, float ancho,
                           ZonaSala[] zonas, List<Panel> paneles)
    {
        Vector3 cuarto = lateral * (ancho / 4f);   // del centro del lado al centro de cada mitad
        MirarCara("Esquina", t, t.position + cuarto, normal, fondo, ancho / 2f, zonas, paneles);
        MirarCara("Esquina", t, t.position - cuarto, normal, fondo, ancho / 2f, zonas, paneles);
    }

    // Si la cara da a una sala, apunta un panel pegado a ella. Si da al exterior, no hace nada.
    static void MirarCara(string pieza, Transform cubo, Vector3 centro, Vector3 normal, float fondo, float ancho,
                          ZonaSala[] zonas, List<Panel> paneles)
    {
        // Del centro del cubo a su superficie hay medio fondo
        Vector3 superficie = centro + normal * (fondo / 2f);

        ZonaSala sala = BuscarSala(superficie + normal * 0.05f, zonas);
        if (sala == null) return;

        Panel panel = new Panel();
        panel.pieza = pieza;
        panel.sala = sala;
        panel.material = NombreMaterial(sala.escuela);
        panel.centro = superficie + normal * (Grosor / 2f);
        panel.normal = normal;
        panel.escala = new Vector3(ancho, cubo.lossyScale.y, Grosor);
        paneles.Add(panel);
    }

    // Devuelve la sala que contiene el punto, o null si está fuera del museo
    static ZonaSala BuscarSala(Vector3 punto, ZonaSala[] zonas)
    {
        foreach (ZonaSala zona in zonas)
        {
            BoxCollider caja = zona.GetComponent<BoxCollider>();
            Vector3 distancia = punto - zona.transform.position;

            // El margen devuelve a la zona el tamaño completo de su sala
            if (Mathf.Abs(distancia.x) < caja.size.x / 2f + MargenZona &&
                Mathf.Abs(distancia.z) < caja.size.z / 2f + MargenZona)
                return zona;
        }
        return null;
    }

    static string NombreMaterial(string escuela)
    {
        switch (escuela)
        {
            case "Pintura italiana": return "Mat_ParedItaliana";
            case "Pintura flamenca": return "Mat_ParedFlamenca";
            case "Pintura española": return "Mat_ParedEspanola";
            case "Pintura alemana": return "Mat_ParedAlemana";
            default: return null;
        }
    }

    // ---------- 3. CAMBIOS EN LA ESCENA ----------

    static void Crear(Panel panel, Transform contenedor)
    {
        // Un grupo por sala, para encontrarlos con facilidad
        string nombreGrupo = "Paneles_" + panel.sala.numero;
        Transform grupo = contenedor.Find(nombreGrupo);
        if (grupo == null)
        {
            grupo = new GameObject(nombreGrupo).transform;
            grupo.SetParent(contenedor, false);
        }

        GameObject cubo = GameObject.CreatePrimitive(PrimitiveType.Cube);
        cubo.name = "Panel_" + panel.pieza;

        // El cubo de Unity trae un collider: se quita, porque ya choca la pared
        Object.DestroyImmediate(cubo.GetComponent<Collider>());

        // LookRotation gira el cubo para que su grosor (eje Z) siga la normal
        cubo.transform.SetParent(grupo, false);
        cubo.transform.SetPositionAndRotation(panel.centro, Quaternion.LookRotation(panel.normal));
        cubo.transform.localScale = panel.escala;

        MeshRenderer dibujo = cubo.GetComponent<MeshRenderer>();
        dibujo.sharedMaterial = CargarMaterial(panel.material);
        dibujo.shadowCastingMode = ShadowCastingMode.Off;   // la sombra ya la da la pared
    }

    // ---------- 4. AYUDANTES ----------

    static Material CargarMaterial(string nombre)
    {
        return AssetDatabase.LoadAssetAtPath<Material>(RutaMateriales + nombre + ".mat");
    }

    static GameObject BuscarRaiz(Scene escena, string nombre)
    {
        foreach (GameObject objeto in escena.GetRootGameObjects())
            if (objeto.name == nombre) return objeto;
        return null;
    }
}
