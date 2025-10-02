using UnityEngine;

public class ChunkGenerator : MonoBehaviour
{
    public int width = 32;     // Ancho del chunk
    public int depth = 32;     // Profundidad del chunk
    public float scale = 0.1f; // Escala del ruido

    public Material tierraMat;
    public Material rocaMat;
    public Material aguaMat;

    void Start()
    {
        GenerarLamina();
    }

    void GenerarLamina()
    {
        for (int x = 0; x < width; x++)
        {
            for (int z = 0; z < depth; z++)
            {
                // Valor de ruido Perlin (0 a 1)
                float noiseValue = Mathf.PerlinNoise(x * scale, z * scale);

                // Crear un cubo
                GameObject bloque = GameObject.CreatePrimitive(PrimitiveType.Cube);
                bloque.transform.position = new Vector3(x, 0, z);
                bloque.transform.parent = this.transform;

                // Asignar color en escala de grises
                Color gris = new Color(noiseValue, noiseValue, noiseValue);
                bloque.GetComponent<Renderer>().material.color = gris;

                //// Valor de ruido Perlin entre 0 y 1
                //float noiseValue = Mathf.PerlinNoise(x * scale, z * scale);

                //GameObject bloque = GameObject.CreatePrimitive(PrimitiveType.Cube);
                //bloque.transform.position = new Vector3(x, 0, z);
                //bloque.transform.parent = this.transform;

                //// Asignar material según el rango
                //if (noiseValue < 0.3f)
                //{
                //    bloque.GetComponent<Renderer>().material = aguaMat;
                //}
                //else if (noiseValue < 0.7f)
                //{
                //    bloque.GetComponent<Renderer>().material = tierraMat;
                //}
                //else
                //{
                //    bloque.GetComponent<Renderer>().material = rocaMat;
                //}
            }
        }
    }
}
