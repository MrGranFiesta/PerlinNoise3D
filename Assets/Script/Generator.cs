using JetBrains.Annotations;
using UnityEngine;


[RequireComponent(typeof(MeshFilter))]
public class Generator : MonoBehaviour
{
    //*-*-*-*  Variables de uso
    public int seed = 0; //valor semilla
    public int rows = 25;
    public int cols = 25;
    public float cellSize = 1.0f; //Ancho de la celdas
    public float cellHeight = 3.0f; // altura

    public float noiseScale = 0.25f;
    public float texCoordScale = 1.0f; //Escala

    public Vector3[] vertex; // para los vértices
    public Vector2[] texCoord; // para la textura
    
    public Color[] colors; // para la textura

    int[] index; //para los triángulos;
    Mesh mesh;// Nuestro modelillo 3D


    // Start is called before the first frame update
    void Start()
    {
        mesh = new Mesh();
        MeshFilter mf = transform.GetComponent<MeshFilter>();
        mf.mesh = mesh;
        RegenerateMesh();// Rollo del arzollo

    }//Start

    private void RegenerateMesh()
    {
        Random.InitState(seed); //inicio con la semilla valores aleatorios
        float rdm = Random.Range(0, 10000f);
        float vscale = 1.0f / texCoordScale; // Conseguimos acercar la escala 

        //Generamos los vértices 
        // Utilizando la posición y las coordenadas de la textura
        int vtxCount = (rows + 1) * (cols + 1);
        vertex = new Vector3[vtxCount];
        texCoord = new Vector2[vtxCount];
        colors = new Color[vtxCount];
        int vtx = 0; //Índice del vértice
        float x = 0f, y = 0f, z = 0f;//Poscinoes
        for (int i = 0; i <= rows; i++)
        {
            x = 0f;
            for (int j = 0; j <= cols; j++)
            {
                //posición
                y = cellHeight * Mathf.PerlinNoise((x * noiseScale) + rdm, (z * noiseScale) + rdm);
                vertex[vtx] = new Vector3(x, y, z);

                //Coordenada de la textura
                texCoord[vtx] = new Vector2(x * vscale, z * vscale);

                colors[vtx] = GenerateColors(y);

                //Siguiente vértice
                vtx++;
                x += cellSize;

            }//2for
            //Actualizo la z
            z += cellSize;

        }//1for

        //Tenemos el mallado y ahora vamos a generar los índices de los triángulos
        int indexCount = rows * cols * 2 * 3; //filas * columnas= tenemos el número de celdas, Cada celda tiene dos triángulos y cada triángulo tiene 3 posiciones
        index = new int[indexCount];
        int ind = 0; //Índice del triángulo
        for (int i = 0; i < rows; i++) //filas, empieza en 0
        {
            int offset = i * (cols + 1); //Calculamos el desplazamiento para acceder a los vértices de la fila actual
            for (int j = 0; j < cols; j++)
            {
                //Obtenemos los 4 vértices que conforman la celda
                int a = offset + j; //Vértice superior izquierdo
                int b = a + cols + 1; //Vértice inferior izquierdo
                int c = b + 1; //Vértice inferior derecho
                int d = a + 1; //Vértice superior derecho

                //Primer triánccculo
                index[ind] = a; //Vértice superior izquierdo
                index[ind + 1] = b; //Vértice inferior izquierdo
                index[ind + 2] = d; //Vértice superior derecho


                //Segundo triánculo
                index[ind + 3] = d; //Vértice superior derecho
                index[ind + 4] = b; //Vértice inferior izquierdo
                index[ind + 5] = c; //Vértice inferior derecho

                //Actualizamos el índice
                ind += 6;//Siguiente celda


            }//2for

        }//1for

        //Mallado
        mesh.Clear();
        mesh.vertices = vertex;
        mesh.uv = texCoord;
        mesh.triangles = index;
        mesh.colors = colors;
        mesh.RecalculateNormals();

    }//RegenerateMesh

    private Color GenerateColors(float height)
    {
        Debug.Log("Height: " + height);
        if (height <= 1f)
        {
            return Color.blue;
        }
        else if (height <= 2f)
        {
            return Color.green;
        }
        else if (height <= 3f)
        {
            return Color.white;
        }
        else
        {
            return Color.yellow;
        }

    }
}// Generator