// ============================================================
//  SessionController.cs   (v2)
//  Start / export sessions from the Quest controllers AND (for
//  desktop testing) the keyboard.
//
//    Left controller X (or keyboard X) -> save a snapshot and keep logging
//    Keyboard M                       -> add a "Marker" event (testing)
//
//  v2 changes:
//   * Controller buttons via OVRInput (as described in the setup guide);
//     before, Update() returned early on the headset because there is
//     no keyboard, so only the keyboard path existed in this script.
//   * X saves to the current session files without ending the session.
//     App quit writes the final data to those same files.
// ============================================================

using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Serialization;

public class SessionController : MonoBehaviour
{
    [Header("Controller Controls (Meta Quest)")]
    public bool enableControllerInput = true;

    [Header("Keyboard Controls (Editor testing)")]
    [FormerlySerializedAs("enableKeyboardNewSession")]
    public bool enableKeyboardEndSession = true;

    private void Start()
    {
        Debug.Log("[SessionController] Started. X = save session snapshot.");

        if (VRLogger.Instance == null)
            Debug.LogWarning("[SessionController] VRLogger.Instance is null at Start. Be sure a VRLogger exists in the scene.");
    }

    private void Update()
    {
        // ── Quest controllers ────────────────────────────────
        if (enableControllerInput)
        {
            if (OVRInput.GetDown(OVRInput.Button.Three))    // X (left)
                SaveSnapshot();
        }

        // ── Keyboard (editor) ────────────────────────────────
        var kb = Keyboard.current;
        if (kb == null) return;

        if (enableKeyboardEndSession && kb.xKey.wasPressedThisFrame)
            SaveSnapshot();

        if (kb.mKey.wasPressedThisFrame)
            VRLogger.Instance?.LogMarker("ManualMarker");
    }

    public void SaveSnapshot()
    {
        if (VRLogger.Instance == null)
        {
            Debug.LogWarning("[SessionController] VRLogger not found in scene!");
            return;
        }
        Debug.Log("[SessionController] Session snapshot requested.");
        VRLogger.Instance.SaveSnapshot();
    }
}
