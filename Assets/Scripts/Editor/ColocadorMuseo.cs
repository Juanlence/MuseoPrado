using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

// Coloca los prefabs del museo según el plano de CLAUDE.md.
// Está en una carpeta "Editor": solo funciona dentro de Unity y no entra en la build.
// Se usa desde el menú "Museo", en la barra superior de Unity.
public static class ColocadorMuseo
{
    const string RutaMuseo = "Assets/Scenes/Museo.unity";
    const string RutaPrueba = "Assets/Scenes/PruebaCaminar.unity";
    const string RutaPrefabs = "Assets/Prefabs/";
    const string NombreContenedor = "Museo_Generado";

    static readonly Vector3 InicioJugador = new Vector3(42f, 1.1f, 6f);

    // ---------- 1. DATOS DEL PLANO ----------

    // Cada sala: x mín, z mín, x máx, z máx
    static readonly int[][] Salas =
    {
        new[] { 4, 0, 44, 10 },     // 49
        new[] { 8, 10, 16, 22 },    // 57B
        new[] { 16, 10, 32, 22 },   // 56B
        new[] { 32, 10, 40, 22 },   // 55B
        new[] { 0, 22, 8, 32 },     // 58
        new[] { 8, 22, 16, 32 },    // 57
        new[] { 16, 22, 32, 32 },   // 56
        new[] { 32, 22, 40, 32 },   // 55
        new[] { 0, 32, 8, 42 },     // 58A
        new[] { 8, 32, 16, 42 },    // 57A
        new[] { 16, 32, 32, 42 },   // 56A
        new[] { 32, 32, 40, 42 },   // 55A
    };

    // Una pieza: dónde va su centro y si sigue el eje X (si no, sigue el eje Z)
    struct Pieza
    {
        public int x, z;
        public bool ejeX;
        public Pieza(bool ejeX, int x, int z) { this.ejeX = ejeX; this.x = x; this.z = z; }
    }

    static Pieza X(int x, int z) { return new Pieza(true, x, z); }
    static Pieza Z(int x, int z) { return new Pieza(false, x, z); }

    static readonly Pieza[] Huecos =
    {
        X(12, 10), X(24, 10), X(36, 10), X(12, 22), X(36, 22), X(4, 32), X(36, 32),
        Z(16, 16), Z(32, 16), Z(8, 28), Z(16, 28), Z(32, 28), Z(8, 38), Z(16, 38), Z(32, 38),
        Z(44, 6),   // entrada
    };
    static readonly Pieza[] Puertas = { Z(4, 6), Z(40, 28) };
    static readonly Pieza[] Ventanas = { X(10, 0), X(18, 0), X(30, 0), X(38, 0) };

    // Cantidades que indica el plano
    static Dictionary<string, int> Esperado()
    {
        return new Dictionary<string, int>
        {
            { "Suelo_2x2", 396 },
            { "Techo_2x2", 396 },
            { "Pared_2m", 140 },
            { "Pared_Hueco_4m", 16 },
            { "Pared_Puerta_4m", 2 },
            { "Pared_Ventana_4m", 4 },
            { "Esquina", 23 },
        };
    }

    // ---------- 2. OPCIONES DEL MENÚ ----------

    [MenuItem("Museo/1. Comprobar plano (no cambia nada)")]
    static void MenuComprobar()
    {
        string resumen;
        List<string> problemas = Comprobar(out resumen);
        if (problemas.Count == 0) Debug.Log("Plano correcto.\n" + resumen);
        else Debug.LogError("Hay problemas:\n- " + string.Join("\n- ", problemas) + "\n" + resumen);
    }

    [MenuItem("Museo/2. Colocar piezas")]
    static void Colocar()
    {
        if (EditorApplication.isPlaying)
        {
            Debug.LogError("Sal del modo Play antes de colocar las piezas.");
            return;
        }

        // Primero se comprueba todo. Si algo falla, no se toca ninguna escena.
        string resumen;
        List<string> problemas = Comprobar(out resumen);
        if (problemas.Count > 0)
        {
            Debug.LogError("No se ha colocado nada:\n- " + string.Join("\n- ", problemas));
            return;
        }

        // Si hay cambios sin guardar, Unity pregunta qué hacer con ellos
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;

        Scene museo = AbrirMuseo();

        // Borra solo lo generado la vez anterior: así no se duplica
        GameObject anterior = BuscarRaiz(museo, NombreContenedor);
        if (anterior != null) Object.DestroyImmediate(anterior);

        Transform contenedor = new GameObject(NombreContenedor).transform;
        foreach (KeyValuePair<string, List<Pieza>> tipo in CalcularPiezas(new List<string>()))
            ColocarTipo(tipo.Key, tipo.Value, contenedor);

        bool jugadorListo = CopiarJugador(museo);

        // Recuento final, ahora con los objetos reales de la escena
        bool cantidadesBien = true;
        foreach (KeyValuePair<string, int> tipo in Esperado())
        {
            Transform grupo = contenedor.Find(tipo.Key);
            if (grupo == null || grupo.childCount != tipo.Value) cantidadesBien = false;
        }

        EditorSceneManager.MarkSceneDirty(museo);
        if (!cantidadesBien || !jugadorListo)
        {
            Debug.LogError("Algo no ha salido bien. La escena NO se ha guardado.");
            return;
        }

        EditorSceneManager.SaveScene(museo);
        Debug.Log("Museo colocado y guardado.\n" + resumen);
    }

    // ---------- 3. CÁLCULO: no toca la escena ----------

    // Devuelve la lista de problemas. Si está vacía, todo está bien.
    public static List<string> Comprobar(out string resumen)
    {
        List<string> problemas = new List<string>();
        Dictionary<string, List<Pieza>> piezas = CalcularPiezas(problemas);
        resumen = "";

        foreach (KeyValuePair<string, int> tipo in Esperado())
        {
            int cantidad = piezas[tipo.Key].Count;
            resumen += tipo.Key + ": " + cantidad + " de " + tipo.Value + "\n";

            if (cantidad != tipo.Value)
                problemas.Add(tipo.Key + ": salen " + cantidad + " y el plano pide " + tipo.Value);
            if (CargarPrefab(tipo.Key) == null)
                problemas.Add("Falta el prefab " + RutaPrefabs + tipo.Key + ".prefab");
        }
        return problemas;
    }

    static Dictionary<string, List<Pieza>> CalcularPiezas(List<string> problemas)
    {
        // Un HashSet es una lista que no admite repetidos: si dos salas
        // comparten un muro o una esquina, solo se guarda una vez.
        HashSet<Pieza> baldosas = new HashSet<Pieza>();
        HashSet<Pieza> tramos = new HashSet<Pieza>();
        HashSet<Pieza> esquinas = new HashSet<Pieza>();

        foreach (int[] sala in Salas)
        {
            int xMin = sala[0], zMin = sala[1], xMax = sala[2], zMax = sala[3];

            // Se avanza de 2 en 2 metros. El +1 da el centro de cada pieza de 2 m.
            for (int x = xMin; x < xMax; x += 2)
                for (int z = zMin; z < zMax; z += 2)
                    baldosas.Add(X(x + 1, z + 1));

            for (int x = xMin; x < xMax; x += 2)
            {
                tramos.Add(X(x + 1, zMin));
                tramos.Add(X(x + 1, zMax));
            }
            for (int z = zMin; z < zMax; z += 2)
            {
                tramos.Add(Z(xMin, z + 1));
                tramos.Add(Z(xMax, z + 1));
            }

            esquinas.Add(X(xMin, zMin));
            esquinas.Add(X(xMin, zMax));
            esquinas.Add(X(xMax, zMin));
            esquinas.Add(X(xMax, zMax));
        }

        // Cada pieza especial mide 4 m: sustituye a dos tramos de 2 m
        QuitarTramos(tramos, Huecos, "Pared_Hueco_4m", problemas);
        QuitarTramos(tramos, Puertas, "Pared_Puerta_4m", problemas);
        QuitarTramos(tramos, Ventanas, "Pared_Ventana_4m", problemas);

        return new Dictionary<string, List<Pieza>>
        {
            { "Suelo_2x2", new List<Pieza>(baldosas) },
            { "Techo_2x2", new List<Pieza>(baldosas) },
            { "Pared_2m", new List<Pieza>(tramos) },
            { "Pared_Hueco_4m", new List<Pieza>(Huecos) },
            { "Pared_Puerta_4m", new List<Pieza>(Puertas) },
            { "Pared_Ventana_4m", new List<Pieza>(Ventanas) },
            { "Esquina", new List<Pieza>(esquinas) },
        };
    }

    static void QuitarTramos(HashSet<Pieza> tramos, Pieza[] especiales, string nombre, List<string> problemas)
    {
        foreach (Pieza p in especiales)
        {
            // Los dos tramos están 1 m antes y 1 m después del centro
            Pieza antes = p.ejeX ? X(p.x - 1, p.z) : Z(p.x, p.z - 1);
            Pieza despues = p.ejeX ? X(p.x + 1, p.z) : Z(p.x, p.z + 1);

            // Remove devuelve false si ahí no había muro (o ya lo usó otra pieza)
            bool habiaAntes = tramos.Remove(antes);
            bool habiaDespues = tramos.Remove(despues);
            if (!habiaAntes || !habiaDespues)
                problemas.Add(nombre + " en (" + p.x + ", " + p.z + ") no encaja en un muro libre");
        }
    }

    // ---------- 4. CAMBIOS EN LA ESCENA ----------

    static void ColocarTipo(string nombre, List<Pieza> piezas, Transform contenedor)
    {
        Transform grupo = new GameObject(nombre).transform;
        grupo.SetParent(contenedor, false);
        GameObject prefab = CargarPrefab(nombre);

        foreach (Pieza p in piezas)
        {
            // InstantiatePrefab mantiene la copia enlazada con su prefab
            GameObject copia = (GameObject)PrefabUtility.InstantiatePrefab(prefab, grupo);
            Quaternion giro = p.ejeX ? Quaternion.identity : Quaternion.Euler(0f, 90f, 0f);
            copia.transform.SetPositionAndRotation(new Vector3(p.x, 0f, p.z), giro);
        }
    }

    static Scene AbrirMuseo()
    {
        if (AssetDatabase.LoadAssetAtPath<SceneAsset>(RutaMuseo) != null)
            return EditorSceneManager.OpenScene(RutaMuseo, OpenSceneMode.Single);

        // Escena nueva con la luz y la cámara de serie
        Scene nueva = EditorSceneManager.NewScene(NewSceneSetup.DefaultGameObjects, NewSceneMode.Single);
        EditorSceneManager.SaveScene(nueva, RutaMuseo);
        return nueva;
    }

    // Copia el Jugador de PruebaCaminar. Si el museo ya tiene uno, lo deja como está.
    static bool CopiarJugador(Scene museo)
    {
        if (BuscarRaiz(museo, "Jugador") != null) return true;

        // Abre la escena de prueba a la vez que el museo, copia y la cierra sin guardar
        Scene prueba = EditorSceneManager.OpenScene(RutaPrueba, OpenSceneMode.Additive);
        GameObject original = BuscarRaiz(prueba, "Jugador");
        if (original != null)
        {
            GameObject copia = Object.Instantiate(original);
            copia.name = "Jugador";
            SceneManager.MoveGameObjectToScene(copia, museo);
            // Sin girar se mira hacia +Z. Con -90° en Y se mira hacia -X.
            copia.transform.SetPositionAndRotation(InicioJugador, Quaternion.Euler(0f, -90f, 0f));

            // El Jugador trae su cámara: la de serie sobra
            GameObject camaraDeSerie = BuscarRaiz(museo, "Main Camera");
            if (camaraDeSerie != null) Object.DestroyImmediate(camaraDeSerie);
        }
        EditorSceneManager.CloseScene(prueba, true);

        if (original == null) Debug.LogError("No hay ningún Jugador en " + RutaPrueba);
        return original != null;
    }

    // ---------- 5. AYUDANTES ----------

    static GameObject CargarPrefab(string nombre)
    {
        return AssetDatabase.LoadAssetAtPath<GameObject>(RutaPrefabs + nombre + ".prefab");
    }

    static GameObject BuscarRaiz(Scene escena, string nombre)
    {
        foreach (GameObject objeto in escena.GetRootGameObjects())
            if (objeto.name == nombre) return objeto;
        return null;
    }
}
