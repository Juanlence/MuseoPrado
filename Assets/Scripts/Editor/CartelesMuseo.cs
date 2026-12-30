using System.Globalization;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

// Cuelga un cartel a cada lado de los pasos entre salas.
// Menú: Museo > 4. Colocar carteles
public static class CartelesMuseo
{
    const string RutaPrefab = "Assets/Prefabs/Cartel_Sala.prefab";
    const float Altura = 3.5f;

    // Texto, X, Z y giro en Y
    static readonly string[,] Datos =
    {
        { "Sala 57B", "12", "9.82", "180" },   // cuelga en la 49
        { "Sala 49", "12", "10.18", "0" },   // cuelga en la 57B
        { "Sala 56B", "24", "9.82", "180" },   // cuelga en la 49
        { "Sala 49", "24", "10.18", "0" },   // cuelga en la 56B
        { "Sala 55B", "36", "9.82", "180" },   // cuelga en la 49
        { "Sala 49", "36", "10.18", "0" },   // cuelga en la 55B
        { "Sala 57", "12", "21.82", "180" },   // cuelga en la 57B
        { "Sala 57B", "12", "22.18", "0" },   // cuelga en la 57
        { "Sala 55", "36", "21.82", "180" },   // cuelga en la 55B
        { "Sala 55B", "36", "22.18", "0" },   // cuelga en la 55
        { "Sala 58A", "4", "31.82", "180" },   // cuelga en la 58
        { "Sala 58", "4", "32.18", "0" },   // cuelga en la 58A
        { "Sala 55A", "36", "31.82", "180" },   // cuelga en la 55
        { "Sala 55", "36", "32.18", "0" },   // cuelga en la 55A
        { "Sala 56B", "15.82", "16", "-90" },   // cuelga en la 57B
        { "Sala 57B", "16.18", "16", "90" },   // cuelga en la 56B
        { "Sala 55B", "31.82", "16", "-90" },   // cuelga en la 56B
        { "Sala 56B", "32.18", "16", "90" },   // cuelga en la 55B
        { "Sala 57", "7.82", "28", "-90" },   // cuelga en la 58
        { "Sala 58", "8.18", "28", "90" },   // cuelga en la 57
        { "Sala 56", "15.82", "28", "-90" },   // cuelga en la 57
        { "Sala 57", "16.18", "28", "90" },   // cuelga en la 56
        { "Sala 55", "31.82", "28", "-90" },   // cuelga en la 56
        { "Sala 56", "32.18", "28", "90" },   // cuelga en la 55
        { "Sala 57A", "7.82", "38", "-90" },   // cuelga en la 58A
        { "Sala 58A", "8.18", "38", "90" },   // cuelga en la 57A
        { "Sala 56A", "15.82", "38", "-90" },   // cuelga en la 57A
        { "Sala 57A", "16.18", "38", "90" },   // cuelga en la 56A
        { "Sala 55A", "31.82", "38", "-90" },   // cuelga en la 56A
        { "Sala 56A", "32.18", "38", "90" },   // cuelga en la 55A
    };

    [MenuItem("Museo/4. Colocar carteles")]
    static void Colocar()
    {
        if (EditorApplication.isPlaying)
        {
            Debug.LogError("Sal del modo Play antes de colocar los carteles.");
            return;
        }

        GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(RutaPrefab);
        if (prefab == null || prefab.GetComponentInChildren<TMP_Text>() == null)
        {
            Debug.LogError("Carteles: no encuentro " + RutaPrefab + " o no tiene un texto dentro.");
            return;
        }

        // Si ya se habían colocado, se quitan y se ponen de nuevo
        GameObject anterior = GameObject.Find("Carteles");
        if (anterior != null) Undo.DestroyObjectImmediate(anterior);

        GameObject grupo = new GameObject("Carteles");
        Undo.RegisterCreatedObjectUndo(grupo, "Colocar carteles");

        int total = Datos.GetLength(0);
        for (int i = 0; i < total; i++)
        {
            GameObject cartel = (GameObject)PrefabUtility.InstantiatePrefab(prefab, grupo.transform);
            cartel.name = "Cartel_" + Datos[i, 0].Replace(" ", "");
            cartel.transform.SetPositionAndRotation(
                new Vector3(Numero(Datos[i, 1]), Altura, Numero(Datos[i, 2])),
                Quaternion.Euler(0f, Numero(Datos[i, 3]), 0f));

            TMP_Text texto = cartel.GetComponentInChildren<TMP_Text>();
            texto.text = Datos[i, 0];
            PrefabUtility.RecordPrefabInstancePropertyModifications(texto);
        }

        EditorSceneManager.MarkSceneDirty(grupo.scene);
        Debug.Log("Carteles colocados: " + total);
    }

    static float Numero(string s)
    {
        return float.Parse(s, CultureInfo.InvariantCulture);
    }
}
