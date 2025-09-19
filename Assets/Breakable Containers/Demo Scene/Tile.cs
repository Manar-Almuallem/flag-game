using UnityEngine;

[RequireComponent(typeof(BoxCollider))]
public class Tile : MonoBehaviour
{
    public Vector2Int GridPos { get; set; }
    public Vector2Int CorrectPos { get; private set; }

    [Header("Highlight (optional)")]
    public Light highlightLight;

    private Material _instancedMat;
    private MeshRenderer _rend;
    private GridManager manager;

    public void Init(GridManager mgr, Vector2Int gridPos, Vector2Int correctPos)
    {
        manager = mgr;
        GridPos = gridPos;
        CorrectPos = correctPos;

        _rend = GetComponent<MeshRenderer>();
        if (_rend != null) _instancedMat = _rend.material; // unique instance
        SetHighlight(false);

        if (highlightLight != null) highlightLight.enabled = false;
    }

    void OnMouseDown()
    {
        manager.SelectByGridPos(GridPos);
        manager.TrySlideBySelected();
    }

    public void SetHighlight(bool on)
    {
        if (highlightLight != null) highlightLight.enabled = on;

        if (_instancedMat != null)
        {
            if (on)
            {
                _instancedMat.EnableKeyword("_EMISSION");
                _instancedMat.SetColor("_EmissionColor", Color.white * 0.6f);
            }
            else
            {
                _instancedMat.SetColor("_EmissionColor", Color.black);
                _instancedMat.DisableKeyword("_EMISSION");
            }
        }
    }

    // Needed for sliding logic
    public void SetGridPos(Vector2Int newPos)
    {
        GridPos = newPos;
    }
}




