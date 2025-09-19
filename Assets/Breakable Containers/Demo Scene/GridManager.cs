using System;
using System.Collections.Generic;
using System.Diagnostics;
using UnityEngine;
using static System.Net.Mime.MediaTypeNames;
using UnityEngine.SceneManagement;
using System.Collections;


#if UNITY_EDITOR
using UnityEditor;
#endif

[ExecuteAlways]
public class GridManager : MonoBehaviour
{
    [Header("Puzzle Settings")]
    [Range(3, 6)]
    public int size = 3;                 // Grid size (3..6)
    public GameObject tilePrefab;        // Cube prefab with MeshRenderer + BoxCollider + Tile.cs
    public Texture2D picture;            // Image to slice across tiles
    public float spacing = 0.05f;        // Gap between cubes
    public float tileScale = 1f;         // World scale of a tile

    [Header("Shuffle (Play Mode)")]
    public bool autoShuffleOnPlay = true;
    public int shuffleMoves = 60;        // Fewer for 3x3
    public float shuffleStepDelay = 0f;  // 0 = instant; >0 to watch it animate

    [Header("Win Reveal")]
    public bool revealFinalPiece = true;
    public float finalPiecePopTime = 0.25f;

    // Runtime state
    private Tile[,] tiles;               // null means empty cell
    private Vector2Int empty;            // coords of the empty cell
    private bool inputLocked = false;

    // Keyboard selection (“cursor”)
    private Vector2Int selected;
    private Tile selectedTile;

    // Win state
    private bool hasRevealed = false;

    // Change tracking for live rebuilds
    private int _lastSize;
    private float _lastSpacing;
    private float _lastTileScale;

    void Awake()
    {
        _lastSize = size;
        _lastSpacing = spacing;
        _lastTileScale = tileScale;
    }

    void Start()
    {
        if (!UnityEngine.Application.isPlaying) return;
        Rebuild();
        if (autoShuffleOnPlay) StartCoroutine(ShuffleCoroutine());
    }

    void Update()
    {
        // Auto-rebuild if you tweak size/spacing/scale during Play
        if (UnityEngine.Application.isPlaying)
        {
            if (size != _lastSize || Mathf.Abs(spacing - _lastSpacing) > 0.0001f || Mathf.Abs(tileScale - _lastTileScale) > 0.0001f)
            {
                _lastSize = size;
                _lastSpacing = spacing;
                _lastTileScale = tileScale;
                Rebuild();
            }
        }

        if (!UnityEngine.Application.isPlaying || inputLocked) return;

        // Mouse support
        if (Input.GetMouseButtonDown(0))
        {
            var cam = Camera.main;
            if (cam)
            {
                var ray = cam.ScreenPointToRay(Input.mousePosition);
                if (Physics.Raycast(ray, out var hit, 100f))
                {
                    var tile = hit.collider.GetComponent<Tile>();
                    if (tile != null)
                    {
                        SelectByGridPos(tile.GridPos);
                        TrySlideBySelected();
                    }
                }
            }
        }

        // Keyboard pointer move
        bool movedPointer = false;
        if (Input.GetKeyDown(KeyCode.LeftArrow)) movedPointer |= MoveSelection(new Vector2Int(-1, 0));
        if (Input.GetKeyDown(KeyCode.RightArrow)) movedPointer |= MoveSelection(new Vector2Int(1, 0));
        if (Input.GetKeyDown(KeyCode.UpArrow)) movedPointer |= MoveSelection(new Vector2Int(0, -1));
        if (Input.GetKeyDown(KeyCode.DownArrow)) movedPointer |= MoveSelection(new Vector2Int(0, 1));
        if (movedPointer) UpdateHighlight();

        // Slide with Space/Enter
        if (Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.Return))
        {
            TrySlideBySelected();
        }
    }

    void OnValidate()
    {
        size = Mathf.Clamp(size, 3, 6);
        if (!isActiveAndEnabled) return;

#if UNITY_EDITOR
        if (!UnityEngine.Application.isPlaying && gameObject.activeInHierarchy)
        {
            EditorApplication.delayCall += () =>
            {
                if (this == null) return; // object deleted
                Rebuild();
            };
        }
#endif
    }

    [ContextMenu("Rebuild Puzzle")]
    public void ContextRebuild() => Rebuild();

    public void Rebuild()
    {
        // Clear existing children
        for (int i = transform.childCount - 1; i >= 0; i--)
        {
            var child = transform.GetChild(i).gameObject;
#if UNITY_EDITOR
            if (!UnityEngine.Application.isPlaying) DestroyImmediate(child);
            else Destroy(child);
#else
            Destroy(child);
#endif
        }

        hasRevealed = false;
        inputLocked = false;

        Generate();
        CenterPuzzle();
        InitSelection();
        UpdateHighlight();
    }

    // ---------- Generation ----------

    void Generate()
    {
        if (tilePrefab == null || picture == null)
        {
            UnityEngine.Debug.LogWarning("Assign tilePrefab and picture on GridManager.");
            tiles = new Tile[0, 0];
            return;
        }

        tiles = new Tile[size, size];
        empty = new Vector2Int(size - 1, size - 1); // leave last cell empty

        float tile = 1f / size; // UV slice size

        for (int r = 0; r < size; r++)
        {
            for (int c = 0; c < size; c++)
            {
                if (r == empty.y && c == empty.x) continue; // skip empty

                GameObject go = Instantiate(tilePrefab, transform);
                go.name = $"Tile_{r}_{c}";
                go.transform.localScale = Vector3.one * tileScale;
                go.transform.localPosition = GridToWorld(r, c);

                // --- UV FIX FOR CUBE: flip U (X) to avoid mirrored front face ---
                var rend = go.GetComponent<MeshRenderer>();
                Material baseMat = rend ? rend.sharedMaterial : null;
                var mat = new Material(baseMat);
                mat.mainTexture = picture;

                // Flip U by using negative X scale; offset compensates the flip.
                Vector2 uvScale = new Vector2(-tile, tile);
                Vector2 uvOffset = new Vector2((c + 1) * tile, r * tile);

                mat.mainTextureScale = uvScale;
                mat.mainTextureOffset = uvOffset;

                if (rend) rend.material = mat;

                // Tile setup
                var tileComp = go.GetComponent<Tile>();
                tileComp.Init(this, new Vector2Int(c, r), new Vector2Int(c, r));
                tiles[r, c] = tileComp;
            }
        }
    }

    Vector3 GridToWorld(int r, int c)
    {
        float gap = (tileScale + spacing);
        return new Vector3(c * gap, 0f, -r * gap);
    }

    void CenterPuzzle()
    {
        float gap = (tileScale + spacing);
        float width = (size - 1) * gap;
        float height = (size - 1) * gap;
        transform.position = -new Vector3(width * 0.5f, 0f, -height * 0.5f);
    }

    // ---------- Moves & checks ----------

    public void TrySlide(Tile tile)
    {
        if (!UnityEngine.Application.isPlaying || inputLocked || tile == null) return;

        var p = tile.GridPos;
        if (Mathf.Abs(p.x - empty.x) + Mathf.Abs(p.y - empty.y) == 1)
        {
            MoveTile(tile, empty);
            empty = p;

            if (IsSolved())
            {
                UnityEngine.Debug.Log("Puzzle solved! ");
                StartCoroutine(RevealFinalPieceCoroutine());
            }
        }
    }

    void MoveTile(Tile tile, Vector2Int toGrid)
    {
        tiles[tile.GridPos.y, tile.GridPos.x] = null;
        tiles[toGrid.y, toGrid.x] = tile;
        tile.GridPos = toGrid;
        tile.transform.localPosition = GridToWorld(toGrid.y, toGrid.x);
    }

    bool IsSolved()
    {
        for (int r = 0; r < size; r++)
        {
            for (int c = 0; c < size; c++)
            {
                if (r == empty.y && c == empty.x) continue; // ignore empty
                var t = tiles[r, c];
                if (t == null) return false;
                if (t.GridPos != t.CorrectPos) return false;
            }
        }
        return true;
    }

    System.Collections.IEnumerator ShuffleCoroutine()
    {
        inputLocked = true;

        var dirs = new Vector2Int[]
        {
            new Vector2Int(1,0), new Vector2Int(-1,0),
            new Vector2Int(0,1), new Vector2Int(0,-1)
        };

        for (int i = 0; i < shuffleMoves; i++)
        {
            var candidates = new List<Tile>();
            foreach (var d in dirs)
            {
                var p = empty + d;
                if (InBounds(p))
                {
                    var t = tiles[p.y, p.x];
                    if (t != null) candidates.Add(t);
                }
            }

            if (candidates.Count > 0)
            {
                var pick = candidates[UnityEngine.Random.Range(0, candidates.Count)];
                var oldPos = pick.GridPos; // capture BEFORE moving
                MoveTile(pick, empty);
                empty = oldPos;
                if (shuffleStepDelay > 0f) yield return new WaitForSeconds(shuffleStepDelay);
            }
        }

        inputLocked = false;
    }

    bool InBounds(Vector2Int p)
    {
        return p.x >= 0 && p.x < size && p.y >= 0 && p.y < size;
    }

    // ---------- Keyboard “cursor” & highlight ----------

    void InitSelection()
    {
        // Find first non-empty tile
        for (int r = 0; r < size; r++)
        {
            for (int c = 0; c < size; c++)
            {
                if (tiles[r, c] != null)
                {
                    selected = new Vector2Int(c, r);
                    selectedTile = tiles[r, c];
                    return;
                }
            }
        }
    }

    public void SelectByGridPos(Vector2Int gridPos)
    {
        if (!InBounds(gridPos)) return;
        if (tiles[gridPos.y, gridPos.x] == null) return; // don't select empty
        selected = gridPos;
        UpdateHighlight();
    }

    bool MoveSelection(Vector2Int dir)
    {
        // Move pointer; if it lands on the empty, keep stepping in that direction until a tile or wall
        var p = selected + dir;
        bool moved = false;

        while (InBounds(p))
        {
            if (tiles[p.y, p.x] != null) { selected = p; moved = true; break; }
            p += dir;
        }
        return moved;
    }

    void UpdateHighlight()
    {
        if (selectedTile != null) selectedTile.SetHighlight(false);
        if (!InBounds(selected)) return;
        selectedTile = tiles[selected.y, selected.x];
        if (selectedTile != null) selectedTile.SetHighlight(true);
    }

    public void TrySlideBySelected()
    {
        if (!InBounds(selected)) return;
        var tile = tiles[selected.y, selected.x];
        if (tile == null) return;

        var p = tile.GridPos;
        if (Mathf.Abs(p.x - empty.x) + Mathf.Abs(p.y - empty.y) == 1)
        {
            MoveTile(tile, empty);
            empty = p;

            // keep selection on the moved tile’s new pos
            selected = tile.GridPos;
            UpdateHighlight();

            if (IsSolved())
            {
                UnityEngine.Debug.Log("Puzzle solved! ");
                StartCoroutine(RevealFinalPieceCoroutine());
            }
        }
    }

    // ---------- Win reveal (with UV flip too) ----------

    System.Collections.IEnumerator RevealFinalPieceCoroutine()
    {
        if (hasRevealed || !revealFinalPiece) yield break;
        hasRevealed = true;

        inputLocked = true; // freeze the board during reveal

        int r = empty.y;
        int c = empty.x;

        GameObject go = Instantiate(tilePrefab, transform);
        go.name = $"FinalTile_{r}_{c}";
        go.transform.localPosition = GridToWorld(r, c);

        // pop-in animation
        Vector3 targetScale = Vector3.one * tileScale;
        go.transform.localScale = Vector3.zero;

        // Apply correct UV slice (same flip logic)
        var rend = go.GetComponent<MeshRenderer>();
        Material baseMat = rend ? rend.sharedMaterial : null;
        var mat = new Material(baseMat);
        mat.mainTexture = picture;

        float tile = 1f / size;
        Vector2 uvScale = new Vector2(-tile, tile);
        Vector2 uvOffset = new Vector2((c + 1) * tile, r * tile);

        mat.mainTextureScale = uvScale;
        mat.mainTextureOffset = uvOffset;

        if (rend) rend.material = mat;

        // Cosmetic only
        var col = go.GetComponent<Collider>();
        if (col) col.enabled = false;

        // Ease-out scale
        float t = 0f;
        while (t < finalPiecePopTime)
        {
            t += Time.deltaTime;
            float k = Mathf.Clamp01(t / finalPiecePopTime);
            k = 1f - Mathf.Pow(1f - k, 3f); // ease-out cubic
            go.transform.localScale = Vector3.LerpUnclamped(Vector3.zero, targetScale, k);
            yield return null;
        }
        go.transform.localScale = targetScale;

        // Keep input locked so solved board stays intact.
        // If you want replay immediately after reveal, uncomment:
        // inputLocked = false;
        Win();

    }
    private void Win()
    {
        if (!hasRevealed)
        {
            hasRevealed = true;
            // Optional: reveal final piece animation here
            StartCoroutine(ChangeSceneAfterDelay(2f)); // 2 seconds delay
        }
    }

    private IEnumerator ChangeSceneAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
        SceneManager.LoadScene("Game2"); // replace "WinScene" with your scene name
    }

}