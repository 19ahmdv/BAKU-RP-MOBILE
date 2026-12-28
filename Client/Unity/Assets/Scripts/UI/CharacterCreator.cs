using UnityEngine;

public class CharacterCreator : MonoBehaviour
{
    public SkinnedMeshRenderer body;
    public int Skin { get; private set; }
    public int Hair { get; private set; }
    public int Clothing { get; private set; }

    public void NextSkin() { SetSkin(Skin+1); }
    public void NextHair() { SetHair(Hair+1); }
    public void NextClothing() { SetClothing(Clothing+1); }

    public void SetSkin(int value)
    {
        Skin=Mathf.Clamp(value%8,0,7);
        if (body != null) body.material.color=Color.HSVToRGB(0.08f,0.35f,0.45f+Skin*0.06f);
    }
    public void SetHair(int value) { Hair=Mathf.Clamp(value%9,0,8); }
    public void SetClothing(int value) { Clothing=Mathf.Clamp(value%13,0,12); }
}
