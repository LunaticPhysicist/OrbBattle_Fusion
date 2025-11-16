using Fusion;
using UnityEngine;

public class PlayerVisual : NetworkBehaviour
{
    [SerializeField] private Renderer bodyRenderer;
    [SerializeField] private Color[] colors;

    public override void Spawned()
    {
        if (bodyRenderer == null)
        {
            bodyRenderer = GetComponentInChildren<Renderer>();
        }

        if (colors == null || colors.Length == 0)
        {
            colors = new Color[]
            {
                Color.cyan,
                Color.magenta,
                Color.yellow,
                Color.green
            };
        }

        int index = Object.InputAuthority.RawEncoded % colors.Length;
        Color chosen = colors[index];

        if (bodyRenderer != null)
        {
            bodyRenderer.material.color = chosen;
        }
    }
}
