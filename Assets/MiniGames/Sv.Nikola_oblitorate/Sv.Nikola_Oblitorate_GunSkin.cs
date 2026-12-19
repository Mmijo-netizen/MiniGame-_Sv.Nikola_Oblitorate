using UnityEngine;
using UnityEngine.UI;

public class GunSkin : MonoBehaviour
{
    // How long the gun should be on screen. Make this bigger for bigger guns.
    public float gunLength = 2.5f;
    // The gun pictures point right. 90 turns them to point up.
    // If a gun points down instead, change this to -90.
    public float rotationZ = 90f;

    void Start()
    {
        Sprite gun = MiniGameManager.Instance.CurrentGun;
        if (gun == null)
        {
            return;
        }

        Debug.Log(gun.name);
        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        if (sr != null)
        {
            sr.sprite = gun;
            // Scale so the gun's length is gunLength, whatever size the picture is
            float scale = gunLength / gun.bounds.size.x;
            transform.localScale = new Vector3(scale, scale, 1f);
            transform.localRotation = Quaternion.Euler(0f, 0f, rotationZ);
            return;
        }

        Image image = GetComponent<Image>();
        if (image != null)
        {
            image.sprite = gun;
            image.preserveAspect = true;
            image.SetNativeSize();
            transform.localScale = Vector3.one * (gunLength / image.rectTransform.sizeDelta.x);
            transform.localRotation = Quaternion.Euler(0f, 0f, rotationZ);
        }
    }
}