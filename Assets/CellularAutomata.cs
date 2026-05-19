using System;
using UnityEngine;
using System.Collections.Generic;


public class CellularAutomata : MonoBehaviour
{
    private Vector3[] verts;  // the vertices of the mesh
	private int[] tris;       // the triangles of the mesh (triplets of integer references to vertices)
	private int ntris = 0;    // the number of triangles that have been created so far

	public int seed = 0; 
    void Start()
    {
        Generate(100, 100, 0.4f);
    }
    void Generate(int width, int height, float chanceAlive)
    {
        UnityEngine.Random.InitState(seed); 
        Material stoneMaterial = Resources.Load<Material>("Textures/stone_material");

        List<Vector3> floorVertsList = new List<Vector3>();
        List<int> floorTrisList = new List<int>();
        List<Vector2> floorUvsList = new List<Vector2>();

        Mesh floor = new Mesh();

        Vector3[] floorVerts = new Vector3[] {

        new Vector3(0, 0, 0),
        new Vector3(width, 0, height),
        new Vector3(width, 0, 0),
        new Vector3(0, 0, height),
        };

        floorVertsList.AddRange(floorVerts);

        Vector2[] floorUVs = new Vector2[]
        {
            new Vector2(0, 0), new Vector2(1, 0), new Vector2(1, 1), new Vector2(0, 1),
        };

        floorUvsList.AddRange(floorUVs);

        int[] floorTris = new int[]
        {
            0, 1, 2, 0, 3, 1,
        };

        floorTrisList.AddRange(floorTris);

        floor.indexFormat = UnityEngine.Rendering.IndexFormat.UInt32; 
        floor.vertices = floorVertsList.ToArray();
        floor.triangles = floorTrisList.ToArray();
        floor.uv = floorUvsList.ToArray();
        floor.RecalculateNormals();

        GameObject f = new GameObject("FloorMesh");
        f.AddComponent<MeshFilter>();
        f.AddComponent<MeshRenderer>();

        Vector3 pos = new Vector3(0, 0 , 0);

        f.transform.position = pos; 

        f.GetComponent<MeshFilter>().mesh = floor;

        Renderer floorRenderer = f.GetComponent<Renderer>();
        floorRenderer.material = stoneMaterial;

        Vector2 tile = new Vector2(width / 10f, height / 10f);
        floorRenderer.material.mainTextureScale = tile;

        Material wallMaterial = Resources.Load<Material>("Textures/wall2");

        bool[,] cellmap = new bool[width, height];

        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                if (UnityEngine.Random.value < chanceAlive)
                {
                    cellmap[x, y] = true;
                }
                else
                {
                    cellmap[x, y] = false;
                }
            }
        }

        for (int i = 20; i < 30; i++)
        {
            for (int j = 0; j < height; j++)
            {
                cellmap[i, j] = true;
            }
        }

        for (int i = 55; i < 60; i++)
        {
            for (int j = 0; j < height; j++)
            {
                cellmap[i, j] = true;
            }
        }

        for (int i = 70; i < 80; i++)
        {
            for (int j = 0; j < height; j++)
            {
                cellmap[i, j] = true;
            }
        }

        for (int i = 0; i < width; i++)
        {
            for (int j = 20; j < 30; j++)
            {
                cellmap[i, j] = true;
            }
        }

        for (int i = 0; i < width; i++)
        {
            for (int j = 55; j < 60; j++)
            {
                cellmap[i, j] = true;
            }
        }

        for (int i = 0; i < width; i++)
        {
            for (int j = 70; j < 80; j++)
            {
                cellmap[i, j] = true;
            }
        }

        for (int i = 0; i < 6; i++)
        {
            cellmap = Step(cellmap);
        }

        Mesh mesh = BuildMesh(cellmap, 6.0f);
        GameObject s = new GameObject("DungeonMesh");
        s.AddComponent<MeshFilter>();
        s.AddComponent<MeshRenderer>();

        Vector3 position = new Vector3(0, 0 , 0);

        s.transform.position = position;  // move this object to a new location

        // associate the mesh with this object
        s.GetComponent<MeshFilter>().mesh = mesh;
        Renderer wallRenderer = s.GetComponent<Renderer>();
        wallRenderer.material = wallMaterial;

        int treasureHiddenLimit = 8;

        while (treasureHiddenLimit != 0)
        {
            int randx = UnityEngine.Random.Range(0, width);
            int randy = UnityEngine.Random.Range(0, height);
            if (!cellmap[randx, randy] && !cellmap[randx + 1, randy] && !cellmap[randx, randy + 1] && !cellmap[randx + 1, randy + 1]
            && !cellmap[randx - 1, randy] && !cellmap[randx, randy - 1] && !cellmap[randx - 1, randy - 1]
            && !cellmap[randx + 1, randy - 1] && !cellmap[randx - 1, randy + 1])
            {
                GameObject chest = Resources.Load<GameObject>("Prefabs/chest");
                Vector3 spawnPosition = new Vector3(randx, 0.25f, randy);
                Quaternion spawnRotation = Quaternion.Euler(0f, UnityEngine.Random.Range(0f, 360f), 0f);
                GameObject chestInstance = GameObject.Instantiate(chest, spawnPosition, spawnRotation);
                treasureHiddenLimit--;
                cellmap[randx, randy] = true;
                cellmap[randx + 1, randy] = true;
                cellmap[randx, randy + 1] = true;
                cellmap[randx + 1, randy + 1] = true;
                cellmap[randx - 1, randy] = true;
                cellmap[randx, randy - 1] = true;
                cellmap[randx - 1, randy - 1] = true;
                cellmap[randx + 1, randy - 1] = true;
                cellmap[randx - 1, randy + 1] = true;
            }
            randx = UnityEngine.Random.Range(0, width);
            randy = UnityEngine.Random.Range(0, height);
        }
    }

    bool[,] Step(bool[,] cellmap)
    {
        bool[,] newMap = new bool[cellmap.GetLength(0), cellmap.GetLength(1)];
        for (int i = 0; i < cellmap.GetLength(0); i++)
        {
            for (int j = 0; j < cellmap.GetLength(1); j++)
            {
                int aliveNeighbors = CountAlive(cellmap, i, j);

                if (cellmap[i, j])
                {
                    if (aliveNeighbors < 3 || aliveNeighbors == 0)
                        newMap[i, j] = false;
                    else
                        newMap[i, j] = true;
                }
                else
                {
                    if (aliveNeighbors < 5 || aliveNeighbors == 0)
                        newMap[i, j] = false;
                    else
                        newMap[i, j] = true;
                }

            }
        }

        List<List<Vector2Int>> regions = GetRegions(newMap);
        List<Vector2Int> largestCave = GetLargestCave(regions);

        for (int i = 0; i < regions.Count; i++)
        {
            if (regions[i] != largestCave)
            {
                List<Vector2Int> path = ClosestPath(regions[i], largestCave);
                Vector2Int vec1 = path[0];
                Vector2Int vec2 = path[1];
                while (vec1 != vec2)
                {
                    if (vec1.x < vec2.x)
                    {
                        vec1.x++;
                    }
                    else if (vec1.x > vec2.x)
                    {
                        vec1.x--;
                    }
                    if (vec1.y < vec2.y)
                    {
                        vec1.y++;
                    }
                    else if (vec1.y > vec2.y)
                    {
                        vec1.y--;
                    }

                    int height = newMap.GetLength(1);
                    int width = newMap.GetLength(0);

                    if (vec1.x >= 0 && vec1.x < width && vec1.y >= 0 && vec1.y < height)
                    {
                        newMap[vec1.x, vec1.y] = false;
                    }

                    if (vec1.x > 0 && vec1.x < width - 1 && vec1.y > 0 && vec1.y < height - 1)
                    {
                        if (newMap[vec1.x + 1, vec1.y] == true && newMap[vec1.x, vec1.y + 1] == true)
                        {
                            newMap[vec1.x + 1, vec1.y] = false;
                            newMap[vec1.x, vec1.y + 1] = false;
                        }
                        else if (newMap[vec1.x - 1, vec1.y] == true && newMap[vec1.x, vec1.y + 1] == true)
                        {
                            newMap[vec1.x - 1, vec1.y] = false;
                            newMap[vec1.x, vec1.y + 1] = false;
                        }
                        else if (newMap[vec1.x - 1, vec1.y] == true && newMap[vec1.x, vec1.y - 1] == true)
                        {
                            newMap[vec1.x - 1, vec1.y] = false;
                            newMap[vec1.x, vec1.y - 1] = false;

                        }
                        else if (newMap[vec1.x + 1, vec1.y] == true && newMap[vec1.x, vec1.y - 1] == true)
                        {
                            newMap[vec1.x + 1, vec1.y] = false;
                            newMap[vec1.x, vec1.y - 1] = false;
                        }
                    }
                }
            }
        }

        return newMap;

    }

    int CountAlive(bool[,] cellmap, int x, int y)
    {
        int count = 0;
        for (int i = -1; i < 2; i++)
        {
            for (int j = -1; j < 2; j++)
            {
                int neighborX = x + i;
                int neighborY = y + j;

                if (i == 0 && j == 0)
                    continue;

                if (neighborX < 0 || neighborY < 0 || neighborX >= cellmap.GetLength(0) || neighborY >= cellmap.GetLength(1))
                {
                    count++;
                }
                else if (cellmap[neighborX, neighborY])
                {
                    count++;
                }
            }
        }

        return count;
    }

    List<Vector2Int> FloodFill(bool[,] cellmap, int x, int y, bool[,] visited)
    {
        List<Vector2Int> region = new List<Vector2Int>();
        Queue<Vector2Int> queue = new Queue<Vector2Int>();

        queue.Enqueue(new Vector2Int(x, y));
        visited[x, y] = true;

        Vector2Int[] directions = {
            new Vector2Int(1, 0),
            new Vector2Int(-1, 0),
            new Vector2Int(0, 1),
            new Vector2Int(0, -1)
        };

        while (queue.Count > 0)
        {
            Vector2Int cell = queue.Dequeue();
            region.Add(cell);

            for (int i = 0; i < directions.Length; i++)
            {
                int newX = cell.x + directions[i].x;
                int newY = cell.y + directions[i].y;

                if (newX >= 0 && newY >= 0 && newX < cellmap.GetLength(0) && newY < cellmap.GetLength(1))
                {
                    if (!visited[newX, newY] && !cellmap[newX, newY])
                    {
                        visited[newX, newY] = true;
                        queue.Enqueue(new Vector2Int(newX, newY));
                    }
                }
            }
        }

        return region;
    }


    List<List<Vector2Int>> GetRegions(bool[,] cellmap)
    {
        bool[,] visited = new bool[cellmap.GetLength(0), cellmap.GetLength(1)];
        List<List<Vector2Int>> regions = new List<List<Vector2Int>>();

        for (int i = 0; i < cellmap.GetLength(0); i++)
        {
            for (int j = 0; j < cellmap.GetLength(1); j++)
            {
                if (!visited[i, j] && !cellmap[i, j])
                {
                    List<Vector2Int> newRegion = FloodFill(cellmap, i, j, visited);
                    regions.Add(newRegion);
                }
            }
        }
        return regions;
    }

    List<Vector2Int> GetLargestCave(List<List<Vector2Int>> regions)
    {
        List<Vector2Int> largest = new List<Vector2Int>();
        for (int i = 0; i < regions.Count; i++)
        {
            if (regions[i].Count > largest.Count)
            {
                largest = regions[i];
            }
        }
        return largest;
    }

    List<Vector2Int> ClosestPath(List<Vector2Int> regionA, List<Vector2Int> regionB)
    {
        List<Vector2Int> bestPath = new List<Vector2Int> { Vector2Int.zero, Vector2Int.zero };
        float bestDistance = float.MaxValue;

        for (int i = 0; i < regionA.Count; i++)
        {
            for (int j = 0; j < regionB.Count; j++)
            {
                float distance = Vector2Int.Distance(regionA[i], regionB[j]);
                if (distance < bestDistance)
                {
                    bestPath[0] = regionA[i];
                    bestPath[1] = regionB[j];
                }
            }
        }
        return bestPath;
    }

    Mesh BuildMesh(bool[,] cellmap, float height = 6f)
    {
        int width = cellmap.GetLength(0);
        int heightMap = cellmap.GetLength(1);

        List<Vector3> vertsList = new List<Vector3>();
        List<int> trisList = new List<int>();
        List<Vector2> uvsList = new List<Vector2>();


        for (int x = 0; x < width; x++)
            {
                for (int y = 0; y < heightMap; y++)
                {
                    if (!cellmap[x, y]) continue;

                    int baseIndex = vertsList.Count;

                    Vector3[] cubeVerts = new Vector3[]
                    {
                    new Vector3(x, height, y),
                    new Vector3(x + 1, height, y),
                    new Vector3(x + 1, height, y + 1),
                    new Vector3(x, height, y + 1),

                    new Vector3(x, 0, y),
                    new Vector3(x + 1, 0, y),
                    new Vector3(x + 1, 0, y + 1),
                    new Vector3(x, 0, y + 1),

                    new Vector3(x, 0, y),
                    new Vector3(x + 1, 0, y),
                    new Vector3(x + 1, height, y),
                    new Vector3(x, height, y),

                    new Vector3(x + 1, 0, y + 1),
                    new Vector3(x, 0, y + 1),
                    new Vector3(x, height, y + 1),
                    new Vector3(x + 1, height, y + 1),

                    new Vector3(x, 0, y + 1),
                    new Vector3(x, 0, y),
                    new Vector3(x, height, y),
                    new Vector3(x, height, y + 1),

                    new Vector3(x + 1, 0, y),
                    new Vector3(x + 1, 0, y + 1),
                    new Vector3(x + 1, height, y + 1),
                    new Vector3(x + 1, height, y)
                    };

                    vertsList.AddRange(cubeVerts);

                    Vector2[] cubeUVs = new Vector2[]
                    {
                        new Vector2(0, 0), new Vector2(1, 0), new Vector2(1, 1), new Vector2(0, 1),
                        new Vector2(0, 0), new Vector2(1, 0), new Vector2(1, 1), new Vector2(0, 1),
                        new Vector2(0, 0), new Vector2(1, 0), new Vector2(1, 1), new Vector2(0, 1),
                        new Vector2(0, 0), new Vector2(1, 0), new Vector2(1, 1), new Vector2(0, 1),
                        new Vector2(0, 0), new Vector2(1, 0), new Vector2(1, 1), new Vector2(0, 1),
                        new Vector2(0, 0), new Vector2(1, 0), new Vector2(1, 1), new Vector2(0, 1)
                    };

                    uvsList.AddRange(cubeUVs);

                    int[] cubeTris = new int[]
                    {
                    1, 0, 2, 2, 0, 3,                
                    4, 6, 5, 4, 7, 6,                
                    9, 8, 10, 10, 8, 11,               
                    13, 12, 14, 14, 12, 15,                
                    17, 16, 18, 18, 16, 19,                
                    21, 20, 22, 22, 20, 23
                    };

                    for (int i = 0; i < cubeTris.Length; i++)
                    {
                        trisList.Add(baseIndex + cubeTris[i]);
                    }
                }
            }

        Mesh mesh = new Mesh();
        mesh.indexFormat = UnityEngine.Rendering.IndexFormat.UInt32; 
        mesh.vertices = vertsList.ToArray();
        mesh.triangles = trisList.ToArray();
        mesh.uv = uvsList.ToArray();
        mesh.RecalculateNormals();

        return mesh;
    }

	void MakeTri(int i1, int i2, int i3) {
		int index = ntris * 3; 
		ntris++;
		tris[index]     = i1;
		tris[index + 1] = i2;
		tris[index + 2] = i3;
	}
	void MakeQuad(int i1, int i2, int i3, int i4) {
		MakeTri (i1, i2, i3);
		MakeTri (i1, i3, i4);
	}
}