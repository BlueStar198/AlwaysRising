using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

[RequireComponent(typeof(Tilemap))]
[RequireComponent(typeof(TilemapCollider2D))]
public class CrumblingTilemapFloor : MonoBehaviour
{
    private enum IslandState
    {
        Intact,
        Shaking,
        Broken
    }

    private sealed class PlatformIsland
    {
        public readonly Vector3Int[] Cells;
        public readonly TileBase[] Tiles;
        public readonly Matrix4x4[] BaseMatrices;
        public readonly Transform ShakeRoot;
        public readonly SpriteRenderer[] ShakeRenderers;
        public IslandState State;
        public float Timer;

        public PlatformIsland(
            int index,
            List<Vector3Int> cells,
            Tilemap tilemap,
            TilemapRenderer tilemapRenderer,
            Color baseTint)
        {
            int count = cells.Count;
            Cells = new Vector3Int[count];
            Tiles = new TileBase[count];
            BaseMatrices = new Matrix4x4[count];
            ShakeRenderers = new SpriteRenderer[count];

            GameObject rootObj = new GameObject("ShakeIsland_" + index);
            rootObj.transform.SetParent(tilemap.transform, false);
            rootObj.SetActive(false);
            ShakeRoot = rootObj.transform;

            for (int i = 0; i < count; i++)
            {
                Vector3Int pos = cells[i];
                Cells[i] = pos;
                Tiles[i] = tilemap.GetTile(pos);
                BaseMatrices[i] = tilemap.GetTransformMatrix(pos);

                tilemap.SetTileFlags(pos, TileFlags.None);
                tilemap.SetColor(pos, baseTint);

                ShakeRenderers[i] = CreateShakeCellRenderer(pos, tilemap, tilemapRenderer, baseTint, ShakeRoot);
            }
        }

        private static SpriteRenderer CreateShakeCellRenderer(
            Vector3Int pos,
            Tilemap tilemap,
            TilemapRenderer tilemapRenderer,
            Color tint,
            Transform parent)
        {
            GameObject cellObj = new GameObject("Cell");
            Transform cellTransform = cellObj.transform;
            cellTransform.SetParent(parent, false);

            Matrix4x4 matrix = tilemap.GetTransformMatrix(pos);
            cellTransform.position = tilemap.GetCellCenterWorld(pos) + (Vector3)matrix.GetColumn(3);
            cellTransform.rotation = matrix.rotation;
            cellTransform.localScale = matrix.lossyScale;

            SpriteRenderer sr = cellObj.AddComponent<SpriteRenderer>();
            sr.sprite = tilemap.GetSprite(pos);
            sr.color = tint;

            if (tilemapRenderer)
            {
                sr.sortingLayerID = tilemapRenderer.sortingLayerID;
                sr.sortingOrder = tilemapRenderer.sortingOrder;
                sr.sharedMaterial = tilemapRenderer.sharedMaterial;
            }

            return sr;
        }
    }

    [Header("References")]
    [Tooltip("Configuracoes de tempo, tremor e diferenciacao visual.")]
    [SerializeField] private CrumblingFloorData data;

    [Tooltip("Tilemap onde estao pintados os blocos falsos.")]
    [SerializeField] private Tilemap tilemap;

    [Tooltip("Renderer do Tilemap para copiar material e sorting order no tremor.")]
    [SerializeField] private TilemapRenderer tilemapRenderer;

    private readonly List<PlatformIsland> _islands = new List<PlatformIsland>();
    private readonly Dictionary<Vector3Int, PlatformIsland> _cellToIsland = new Dictionary<Vector3Int, PlatformIsland>();
    private readonly ContactPoint2D[] _contacts = new ContactPoint2D[8];

    private static readonly Vector3Int[] NeighborOffsets =
    {
        new Vector3Int(1, 0, 0),
        new Vector3Int(-1, 0, 0),
        new Vector3Int(0, 1, 0),
        new Vector3Int(0, -1, 0)
    };

    private const float TopLandingNormalThreshold = -0.5f;
    private const float CellProbeDepth = 0.05f;
    private const string PlayerTag = "Player";

    private void Reset()
    {
        tilemap = GetComponent<Tilemap>();
        tilemapRenderer = GetComponent<TilemapRenderer>();
    }

    private void Awake()
    {
        if (!tilemap) tilemap = GetComponent<Tilemap>();
        if (!tilemapRenderer) tilemapRenderer = GetComponent<TilemapRenderer>();

        if (tilemap) tilemap.color = Color.white;
        BuildIslands();
    }

    private void OnValidate()
    {
        if (Application.isPlaying) return;
        if (!tilemap) tilemap = GetComponent<Tilemap>();
        if (!tilemapRenderer) tilemapRenderer = GetComponent<TilemapRenderer>();
        ApplyEditorPreviewTint();
    }

    private void Update()
    {
        if (!data || !tilemap) return;

        float dt = Time.deltaTime;
        for (int i = 0; i < _islands.Count; i++)
            TickIsland(_islands[i], dt);
    }

    private void OnCollisionStay2D(Collision2D collision)
    {
        if (!data || !tilemap || !collision.collider.CompareTag(PlayerTag)) return;

        int contactCount = collision.GetContacts(_contacts);
        for (int i = 0; i < contactCount; i++)
        {
            ContactPoint2D contact = _contacts[i];
            if (contact.normal.y > TopLandingNormalThreshold) continue;

            Vector3 probeWorld = contact.point + Vector2.down * CellProbeDepth;
            Vector3Int cellPos = tilemap.WorldToCell(probeWorld);

            if (_cellToIsland.TryGetValue(cellPos, out PlatformIsland island))
                TriggerCrumble(island);
        }
    }

    private void ApplyEditorPreviewTint()
    {
        if (!tilemap || !data) return;
        tilemap.color = data.baseTint;
    }

    private void BuildIslands()
    {
        _islands.Clear();
        _cellToIsland.Clear();

        if (!tilemap || !data) return;

        tilemap.CompressBounds();
        BoundsInt bounds = tilemap.cellBounds;
        HashSet<Vector3Int> visited = new HashSet<Vector3Int>();
        Queue<Vector3Int> queue = new Queue<Vector3Int>();
        List<Vector3Int> currentGroup = new List<Vector3Int>();

        foreach (Vector3Int pos in bounds.allPositionsWithin)
        {
            if (!tilemap.HasTile(pos) || visited.Contains(pos)) continue;

            CollectConnectedCells(pos, visited, queue, currentGroup);
            RegisterIsland(currentGroup);
        }
    }

    private void CollectConnectedCells(
        Vector3Int start,
        HashSet<Vector3Int> visited,
        Queue<Vector3Int> queue,
        List<Vector3Int> result)
    {
        result.Clear();
        queue.Clear();
        queue.Enqueue(start);
        visited.Add(start);

        while (queue.Count > 0)
        {
            Vector3Int current = queue.Dequeue();
            result.Add(current);

            for (int i = 0; i < NeighborOffsets.Length; i++)
            {
                Vector3Int next = current + NeighborOffsets[i];
                if (!tilemap.HasTile(next) || !visited.Add(next)) continue;
                queue.Enqueue(next);
            }
        }
    }

    private void RegisterIsland(List<Vector3Int> cells)
    {
        PlatformIsland island = new PlatformIsland(_islands.Count, cells, tilemap, tilemapRenderer, data.baseTint);
        _islands.Add(island);

        for (int i = 0; i < island.Cells.Length; i++)
            _cellToIsland[island.Cells[i]] = island;
    }

    private void TriggerCrumble(PlatformIsland island)
    {
        if (island.State != IslandState.Intact) return;

        island.State = IslandState.Shaking;
        island.Timer = data.crumbleDelay;

        // Oculta o Tilemap original e ativa o grupo de sprites para tremer toda a ilha em sincronia.
        for (int i = 0; i < island.Cells.Length; i++)
            tilemap.SetColor(island.Cells[i], Color.clear);

        island.ShakeRoot.gameObject.SetActive(true);
    }

    private void TickIsland(PlatformIsland island, float dt)
    {
        if (island.State == IslandState.Intact) return;

        island.Timer -= dt;

        if (island.State == IslandState.Shaking)
        {
            if (island.Timer <= 0f)
            {
                BreakIsland(island);
                return;
            }

            UpdateShakeVisual(island);
            return;
        }

        if (island.State == IslandState.Broken && island.Timer <= 0f)
            RestoreIsland(island);
    }

    private void UpdateShakeVisual(PlatformIsland island)
    {
        float progress = 1f - Mathf.Clamp01(island.Timer / data.crumbleDelay);
        float offsetX = Mathf.Sin(Time.time * data.shakeFrequency) * data.shakeAmplitude;
        island.ShakeRoot.localPosition = new Vector3(offsetX, 0f, 0f);

        Color tint = Color.Lerp(data.baseTint, data.warningTint, progress);
        for (int i = 0; i < island.ShakeRenderers.Length; i++)
            island.ShakeRenderers[i].color = tint;
    }

    private void BreakIsland(PlatformIsland island)
    {
        island.State = IslandState.Broken;
        island.Timer = data.respawnDelay;

        island.ShakeRoot.localPosition = Vector3.zero;
        island.ShakeRoot.gameObject.SetActive(false);

        for (int i = 0; i < island.Cells.Length; i++)
            tilemap.SetTile(island.Cells[i], null);
    }

    private void RestoreIsland(PlatformIsland island)
    {
        island.State = IslandState.Intact;
        island.Timer = 0f;

        for (int i = 0; i < island.Cells.Length; i++)
            tilemap.SetTile(island.Cells[i], island.Tiles[i]);

        // Aplica cor e flags apos todos os SetTile para o RuleTile nao sobrescrever ao atualizar vizinhos.
        for (int i = 0; i < island.Cells.Length; i++)
        {
            Vector3Int pos = island.Cells[i];
            tilemap.SetTileFlags(pos, TileFlags.None);
            tilemap.SetTransformMatrix(pos, island.BaseMatrices[i]);
            tilemap.SetColor(pos, data.baseTint);
        }
    }
}
