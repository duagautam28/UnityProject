using UnityEngine;
using UnityEngine.XR;
using UnityEngine.XR.Interaction.Toolkit;

public class VRScissor : MonoBehaviour
{
    public Transform leftBlade;
    public Transform rightBlade;
    public float maxAngle = 20f;

    private XRGrabInteractable grabInteractable;
    private XRNode controllingHand = XRNode.RightHand;

    void Start()
    {
        grabInteractable = GetComponentInChildren<XRGrabInteractable>();
        grabInteractable.selectEntered.AddListener(OnGrab);
        grabInteractable.selectExited.AddListener(OnRelease);
    }

    void OnGrab(SelectEnterEventArgs args)
    {
        // Figure out which controller is holding it
        if (args.interactorObject.transform.name.ToLower().Contains("left"))
            controllingHand = XRNode.LeftHand;
        else
            controllingHand = XRNode.RightHand;
    }

    void OnRelease(SelectExitEventArgs args)
    {
        // Reset to default hand
        controllingHand = XRNode.RightHand;
    }

    void Update()
    {
        if (grabInteractable.isSelected)
        {
            // Read grip value (0–1) from the active hand
            InputDevices.GetDeviceAtXRNode(controllingHand)
                .TryGetFeatureValue(CommonUsages.grip, out float gripValue);

            // Rotate blades according to grip
            float angle = gripValue * maxAngle;
            leftBlade.localRotation = Quaternion.Euler(0, 0, angle);
            rightBlade.localRotation = Quaternion.Euler(0, 0, -angle);
        }
    }
}
