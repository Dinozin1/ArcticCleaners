using System.Collections.Generic;
using UnityEngine;

public class SnowField : MonoBehaviour
{
    public static SnowField I;

    [Header("Ligações")]
    public Terrain terrain;

    [Header("Neve")]
    public float snowPerSquareMeter = 1.7f;  // unidades de neve por m²
    public float snowDepth = 0.3f;           // altura da camada de neve (m)

    const int Chunk = 64;    // células por bloco de atualização
    const int Band = 256;    // linhas por lote no arranque

    TerrainData td;
    int res, hr;
    float cellX, cellZ, cellSnow, eps;
    float[,] snow;           // [z, x]
    float[,] origHeights;    // relevo original [z, x]
    float depthN;            // snowDepth normalizado (0..1)

    int chunksPerSide;
    bool[] chunkDirty;
    List<int> dirtyList = new List<int>();
    float nextFlush;

    struct Cell { public float d; public int x, z; }
    List<Cell> scratch = new List<Cell>();

    public int TotalCells { get; private set; }
    public int CleanCells { get; private set; }
    public float CleanPercent => 100f * CleanCells / Mathf.Max(1, TotalCells);

    void Awake() { I = this; }

    void Start()
    {
        td = terrain.terrainData;
        res = td.alphamapResolution;
        hr = td.heightmapResolution;

        if (hr != res + 1)
        {
            Debug.LogError($"SnowField: Heightmap Resolution ({hr}) tem de ser Control Texture Resolution + 1 ({res + 1}). " +
                           "Usa o menu do componente (três pontinhos) para configurar a resolução.");
            enabled = false;
            return;
        }

        cellX = td.size.x / res;
        cellZ = td.size.z / res;
        cellSnow = snowPerSquareMeter * cellX * cellZ;
        eps = cellSnow * 0.001f;
        depthN = snowDepth / td.size.y;
        TotalCells = res * res;

        snow = new float[res, res];
        for (int z = 0; z < res; z++)
            for (int x = 0; x < res; x++)
                snow[z, x] = cellSnow;

        chunksPerSide = Mathf.CeilToInt(res / (float)Chunk);
        chunkDirty = new bool[chunksPerSide * chunksPerSide];

        ResetTerrain();
    }

    // Textura toda neve + relevo elevado pela altura da neve
    void ResetTerrain()
    {
        int layers = td.alphamapLayers;

        for (int z0 = 0; z0 < res; z0 += Band)
        {
            int h = Mathf.Min(Band, res - z0);
            var b = new float[h, res, layers];
            for (int z = 0; z < h; z++)
                for (int x = 0; x < res; x++)
                    b[z, x, 0] = 1f;
            td.SetAlphamaps(0, z0, b);
        }

        origHeights = td.GetHeights(0, 0, hr, hr);
        for (int z0 = 0; z0 < hr; z0 += Band)
        {
            int h = Mathf.Min(Band, hr - z0);
            var b = new float[h, hr];
            for (int z = 0; z < h; z++)
                for (int x = 0; x < hr; x++)
                    b[z, x] = Mathf.Min(1f, origHeights[z0 + z, x] + depthN);
            td.SetHeightsDelayLOD(0, z0, b);
        }
        td.SyncHeightmap();
    }

    // Devolve o relevo original ao sair do Play
    void OnDestroy()
    {
        if (td != null && origHeights != null)
            td.SetHeights(0, 0, origHeights);
    }

    // budget = máximo de neve a remover; maxTotal = espaço na mochila
    public float Clean(Vector3 worldPos, float radius, float budget, float maxTotal)
    {
        float limit = Mathf.Min(budget, maxTotal);
        if (limit <= eps) return 0f;

        Vector3 p = worldPos - terrain.transform.position;
        float fx = p.x / cellX, fz = p.z / cellZ;
        int cx = Mathf.FloorToInt(fx), cz = Mathf.FloorToInt(fz);
        int rx = Mathf.CeilToInt(radius / cellX) + 1;
        int rz = Mathf.CeilToInt(radius / cellZ) + 1;
        float r2 = radius * radius;

        scratch.Clear();
        for (int z = cz - rz; z <= cz + rz; z++)
            for (int x = cx - rx; x <= cx + rx; x++)
            {
                if (x < 0 || z < 0 || x >= res || z >= res) continue;
                if (snow[z, x] <= 0f) continue;
                float dx = (x + 0.5f - fx) * cellX, dz = (z + 0.5f - fz) * cellZ;
                float d2 = dx * dx + dz * dz;
                if (d2 > r2) continue;
                scratch.Add(new Cell { d = d2, x = x, z = z });
            }

        scratch.Sort((a, b) => a.d.CompareTo(b.d));   // mais perto da mira primeiro

        float removed = 0f;
        foreach (var c in scratch)
        {
            float take = Mathf.Min(snow[c.z, c.x], limit - removed);
            snow[c.z, c.x] -= take;
            removed += take;
            if (snow[c.z, c.x] <= eps) CleanCell(c.x, c.z);
            if (removed >= limit - eps) break;
        }
        return removed;
    }

    void CleanCell(int x, int z)
    {
        snow[z, x] = 0f;
        CleanCells++;
        for (int dz = 0; dz <= 1; dz++)
            for (int dx = 0; dx <= 1; dx++)
                MarkVertex(x + dx, z + dz);
    }

    bool CellIsClean(int x, int z) =>
        x >= 0 && z >= 0 && x < res && z < res && snow[z, x] <= 0f;

    // um vértice fica rebaixado se alguma das 4 células à volta estiver limpa
    bool IsLowered(int vx, int vz) =>
        CellIsClean(vx - 1, vz - 1) || CellIsClean(vx, vz - 1) ||
        CellIsClean(vx - 1, vz)     || CellIsClean(vx, vz);

    void MarkVertex(int vx, int vz)
    {
        int cx = Mathf.Min(vx / Chunk, chunksPerSide - 1);
        int cz = Mathf.Min(vz / Chunk, chunksPerSide - 1);
        MarkChunk(cx, cz);

        bool bx = vx % Chunk == 0 && vx > 0 && vx < res;
        bool bz = vz % Chunk == 0 && vz > 0 && vz < res;
        if (bx) MarkChunk(cx - 1, cz);
        if (bz) MarkChunk(cx, cz - 1);
        if (bx && bz) MarkChunk(cx - 1, cz - 1);
    }

    void MarkChunk(int cx, int cz)
    {
        int idx = cz * chunksPerSide + cx;
        if (chunkDirty[idx]) return;
        chunkDirty[idx] = true;
        dirtyList.Add(idx);
    }

    void Update()
    {
        if (dirtyList.Count == 0 || Time.time < nextFlush) return;
        nextFlush = Time.time + 0.1f;

        int n = Mathf.Min(dirtyList.Count, 8);
        for (int i = 0; i < n; i++) FlushChunk(dirtyList[i]);
        dirtyList.RemoveRange(0, n);

        td.SyncHeightmap();
    }

    void FlushChunk(int idx)
    {
        chunkDirty[idx] = false;
        int x0 = (idx % chunksPerSide) * Chunk;
        int z0 = (idx / chunksPerSide) * Chunk;
        int w = Mathf.Min(Chunk, res - x0), h = Mathf.Min(Chunk, res - z0);
        int layers = td.alphamapLayers;

        // textura: neve onde ainda há neve, chão onde está limpo
        var a = new float[h, w, layers];
        for (int z = 0; z < h; z++)
            for (int x = 0; x < w; x++)
            {
                bool hasSnow = snow[z0 + z, x0 + x] > 0f;
                a[z, x, 0] = hasSnow ? 1f : 0f;
                if (layers > 1) a[z, x, 1] = hasSnow ? 0f : 1f;
            }
        td.SetAlphamaps(x0, z0, a);

        // relevo: chão original onde limpo, chão + neve onde não
        var hm = new float[h + 1, w + 1];
        for (int z = 0; z <= h; z++)
            for (int x = 0; x <= w; x++)
            {
                int vx = x0 + x, vz = z0 + z;
                float v = origHeights[vz, vx];
                if (!IsLowered(vx, vz)) v = Mathf.Min(1f, v + depthN);
                hm[z, x] = v;
            }
        td.SetHeightsDelayLOD(x0, z0, hm);
    }

#if UNITY_EDITOR
    [ContextMenu("Resolução média (2049 / 2048)")]
    void SetResMedium() { SetRes(2049, 2048); }

    [ContextMenu("Resolução alta (4097 / 4096)")]
    void SetResHigh() { SetRes(4097, 4096); }

    void SetRes(int heightmap, int alphamap)
    {
        var d = terrain.terrainData;
        d.heightmapResolution = heightmap;   // reamostra o relevo existente
        d.alphamapResolution = alphamap;
        UnityEditor.EditorUtility.SetDirty(d);
        Debug.Log($"Resolução definida: heightmap {heightmap}, control texture {alphamap}.");
    }
#endif
}