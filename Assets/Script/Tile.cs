using System;
using UnityEngine;

public class Tile : MonoBehaviour
{
    [SerializeField] private Color baseColor, offset;
    [SerializeField] private SpriteRenderer Renderer;
    [SerializeField] private GameObject hightlight;

    public void Init(bool isoffset)
    {
        Renderer.color = isoffset ? offset : baseColor;
    }

    private void OnMouseEnter()
    {
        hightlight.SetActive(true);
    }
    private void OnMouseExit()
    {
        hightlight.SetActive(false);
    }

}
  