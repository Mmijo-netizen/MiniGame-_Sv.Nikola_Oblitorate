using UnityEngine;
using UnityEngine.UI;

public class GunSkin : MonoBehaviour
{
    void Start()
    {
        Sprite gun = MiniGameManager.Instance.CurrentGun;
        if (gun == null)
        {
            return;
        }

        Image image = GetComponent<Image>();
        if (image != null)
        {
            image.sprite = gun;
            // Keeps the gun from looking stretched
            image.preserveAspect = true;
            return;
        }

        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        if (sr != null)
        {
            sr.sprite = gun;
        }
    }
}