using System.Collections;
using UnityEngine;
using UnityEngine.UI;

/// <summary>Animates one reel. The result is decided before the animation starts.</summary>
public class Reel : MonoBehaviour
{
    [SerializeField] private Image[] cells;           // 5 images, reused while scrolling
    [SerializeField] private float cellHeight = 105f;

    private const int Pad = 2; // symbols kept above and below the centre
    private Sprite[] strip;
    private int centre;

    public void Setup(SlotSymbol[] symbols)
    {
        strip = RandomStrip(symbols, Pad * 2 + 1);
        centre = Pad;
        Draw(centre * cellHeight);
    }

    public IEnumerator Spin(SlotSymbol[] symbols, int result, int steps, float duration)
    {
        Sprite[] next = RandomStrip(symbols, steps + Pad * 2 + 1);
        // Start with what is on screen now, so nothing jumps.
        for (int i = -Pad; i <= Pad; i++) next[Pad + i] = strip[centre + i];
        next[Pad + steps] = symbols[result].sprite;
        strip = next;
        centre = Pad + steps;

        float from = Pad * cellHeight, to = centre * cellHeight;
        for (float t = 0; t < duration; t += Time.deltaTime)
        {
            Draw(Mathf.LerpUnclamped(from, to, Ease(t / duration)));
            yield return null;
        }
        Draw(to);
    }

    // Slow start, fast middle, small overshoot and bounce back at the end.
    private static float Ease(float t)
    {
        const float overshoot = 0.5f;
        float u = Mathf.Pow(t, 1.4f) - 1f;
        return 1f + (overshoot + 1f) * u * u * u + overshoot * u * u;
    }

    private void Draw(float scroll)
    {
        int middle = Mathf.RoundToInt(scroll / cellHeight);
        for (int i = 0; i < cells.Length; i++)
        {
            int index = Mathf.Clamp(middle + i - Pad, 0, strip.Length - 1);
            cells[i].sprite = strip[index];
            cells[i].rectTransform.anchoredPosition = new Vector2(0, index * cellHeight - scroll);
        }
    }

    private static Sprite[] RandomStrip(SlotSymbol[] symbols, int length)
    {
        var result = new Sprite[length];
        for (int i = 0; i < length; i++) result[i] = symbols[Random.Range(0, symbols.Length)].sprite;
        return result;
    }
}
