using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class GridManager : MonoBehaviour
{
    [SerializeField] private int width, height;
    [SerializeField] private Tile tilePrefab;
    [SerializeField] private Transform cam;


    private Dictionary<Vector2, Tile> tiles;

    void Start()
    {
        GrenerateGrid();

    }
    void GrenerateGrid()
    {
        tiles = new Dictionary<Vector2, Tile>();
        for (int i = 0; i < width; i++)
        {
            for (int j = 0; j < height; j++) 
            {
                var spawnedTile = Instantiate(tilePrefab, new Vector3(i, j), Quaternion.identity);
                spawnedTile.name = $"Tile {i} {j}";

                // تبسيط منطق لوحة الشطرنج باستخدام زوجية المجموع
                bool isOffset = (i + j) % 2 != 0;
                spawnedTile.Init(isOffset);

                tiles[new Vector2(i, j)] = spawnedTile;
            }

        }
        if (cam != null)
        {
            cam.position = new Vector3((float)width / 2f - 0.5f, (float)height / 2f - 0.5f, -10f);
        }
    }

    public Tile getTileAtPosition(Vector2 pos)
    {
        if(tiles.TryGetValue(pos, out var tile))
        {
            return tile;
        }
        return null;
    }
}
