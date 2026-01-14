using UnityEngine;
using UnityEngine.XR.Interaction.Toolkit;

[RequireComponent(typeof(XRGrabInteractable))]
public class GrabWithOffset : MonoBehaviour
{
    [Header("Offset dari tangan saat di-grab")]
    public Vector3 positionOffset = new Vector3(0f, 0f, 0.3f); // di depan tangan
    public Vector3 rotationOffset = Vector3.zero; // bisa sesuaikan rotasi

    private XRGrabInteractable grabInteractable;

    void Awake()
    {
        grabInteractable = GetComponent<XRGrabInteractable>();
        grabInteractable.selectEntered.AddListener(OnGrab);
    }

    void OnGrab(SelectEnterEventArgs args)
    {
        // ambil tangan yang nge-grab
        Transform hand = args.interactorObject.transform;

        // set posisi di depan tangan sesuai offset
        transform.position = hand.position + hand.TransformVector(positionOffset);

        // set rotasi sesuai offset
        transform.rotation = hand.rotation * Quaternion.Euler(rotationOffset);
    }
}
