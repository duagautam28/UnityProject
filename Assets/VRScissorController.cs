using UnityEngine;
using UnityEngine.XR;
using UnityEngine.XR.Interaction.Toolkit;
using System.Collections.Generic;

public class VRScissorController : MonoBehaviour
{
    public Transform leftBlade;
    public Transform rightBlade;
    public float maxAngle = 20f;

    private XRBaseInteractor currentInteractor;
    private XRGrabInteractable grabInteractable;

    void Start()
    {
        grabInteractable = GetComponent<XRGrabInteractable>();
        grabInteractable.selectEntered.AddListener(OnGrab);
        grabInteractable.selectExited.AddListener(OnRelease);
        Debug.Log("Scissor Controller initialized (XR Device Simulator Compatible).");
    }

    void OnGrab(SelectEnterEventArgs args)
    {
        currentInteractor = args.interactorObject as XRBaseInteractor;
        Debug.Log("Scissor grabbed by: " + (currentInteractor != null ? currentInteractor.name : "NULL"));
    }

    void OnRelease(SelectExitEventArgs args)
    {
        Debug.Log("Scissor released.");
        currentInteractor = null;
    }

    void Update()
    {
        if (currentInteractor == null) return;

        float gripValue = GetGripValue();

        if (gripValue >= 0f) // Valid grip value found
        {
            float angle = gripValue * maxAngle;

            if (leftBlade != null)
            {
                leftBlade.localRotation = Quaternion.Euler(
                    leftBlade.localEulerAngles.x,
                    leftBlade.localEulerAngles.y,
                    angle);
            }

            if (rightBlade != null)
            {
                rightBlade.localRotation = Quaternion.Euler(
                    rightBlade.localEulerAngles.x,
                    rightBlade.localEulerAngles.y,
                    -angle);
            }

            Debug.Log($"Grip={gripValue:F2}, Angle={angle:F1}°");
        }
    }

    private float GetGripValue()
    {
        // Method 1: Try to get from the specific hand node
        XRNode handNode = GetHandNode();
        UnityEngine.XR.InputDevice device = UnityEngine.XR.InputDevices.GetDeviceAtXRNode(handNode);

        if (device.isValid && device.TryGetFeatureValue(UnityEngine.XR.CommonUsages.grip, out float gripValue))
        {
            return gripValue;
        }

        // Method 2: Try all available controllers (XR Device Simulator fallback)
        var devices = new List<UnityEngine.XR.InputDevice>();
        UnityEngine.XR.InputDevices.GetDevicesWithCharacteristics(InputDeviceCharacteristics.Controller, devices);

        foreach (var d in devices)
        {
            if (d.TryGetFeatureValue(UnityEngine.XR.CommonUsages.grip, out gripValue))
            {
                return gripValue;
            }
        }

        // Method 3: Last resort - check all input devices
        UnityEngine.XR.InputDevices.GetDevices(devices);
        foreach (var d in devices)
        {
            if (d.TryGetFeatureValue(UnityEngine.XR.CommonUsages.grip, out gripValue))
            {
                return gripValue;
            }
        }

        return -1f; // No valid grip value found
    }

    private XRNode GetHandNode()
    {
        if (currentInteractor == null) return XRNode.RightHand;

        // Check interactor name
        string name = currentInteractor.name.ToLower();
        if (name.Contains("left")) return XRNode.LeftHand;
        if (name.Contains("right")) return XRNode.RightHand;

        // Check XRController component
        var xrController = currentInteractor.GetComponent<XRController>();
        if (xrController != null)
        {
            return xrController.controllerNode;
        }

        return XRNode.RightHand; // Default
    }

    void OnDestroy()
    {
        if (grabInteractable != null)
        {
            grabInteractable.selectEntered.RemoveListener(OnGrab);
            grabInteractable.selectExited.RemoveListener(OnRelease);
        }
    }
}