using UnityEngine;

public class ScrollTexture : MonoBehaviour
{
    public float scrollSpeed = 0.5f;
    private Renderer _rend;

    void Start()
    {
        _rend = GetComponent<Renderer>();
    }

    void Update()
    {
        // Calculate the new offset
        Vector2 offset = _rend.material.mainTextureOffset;
        offset.x += Time.deltaTime * scrollSpeed;
        
        // Apply the offset
        _rend.material.mainTextureOffset = offset;
    }
}
