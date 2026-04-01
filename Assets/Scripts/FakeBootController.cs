using UnityEngine;
using UnityEngine.UIElements;
using System.Collections;

public class FakeBootController : MonoBehaviour
{
    private VisualElement bootRoot;
    private VisualElement bootOverlay;
    private VisualElement progressFill;
    private Label statusLabel;

    private string[] messages =
    {
        "Loading kernel...",
        "Mounting drives...",
        "Reading user data...",
        "Applying policies...",
        "Finalizing..."
    };

    private void OnEnable()
    {
        var doc = GetComponent<UIDocument>();
        var root = doc.rootVisualElement;

        // ✅ Wait until the UI is fully attached
        root.RegisterCallback<AttachToPanelEvent>(OnUIReady);
    }

    private void OnUIReady(AttachToPanelEvent evt)
    {
        var root = GetComponent<UIDocument>().rootVisualElement;

        bootRoot = root.Q<VisualElement>("bootRoot");

        if (bootRoot == null)
        {
            Debug.LogError("❌ bootRoot NOT FOUND");
            return;
        }

        bootOverlay = bootRoot.Q<VisualElement>("bootOverlay");
        progressFill = bootRoot.Q<VisualElement>("progressFill");
        statusLabel = bootRoot.Q<Label>("statusLabel");

        Debug.Log(bootOverlay == null ? "❌ bootOverlay NOT FOUND" : "✅ bootOverlay OK");
        Debug.Log(progressFill == null ? "❌ progressFill NOT FOUND" : "✅ progressFill OK");
        Debug.Log(statusLabel == null ? "❌ statusLabel NOT FOUND" : "✅ statusLabel OK");

        if (bootOverlay == null || progressFill == null || statusLabel == null)
            return;

        // Ensure overlay is visible
        bootRoot.style.display = DisplayStyle.Flex;
        bootOverlay.style.display = DisplayStyle.Flex;
        bootOverlay.style.opacity = 1f;
        bootOverlay.BringToFront();

        // Lock desktop input during boot
        root.pickingMode = PickingMode.Ignore;

        StartCoroutine(FakeBoot());
    }

    IEnumerator FakeBoot()
    {
        float progress = 0f;

        for (int i = 0; i < messages.Length; i++)
        {
            statusLabel.text = messages[i];

            float target = (i + 1f) / messages.Length;

            while (progress < target)
            {
                progress += Time.deltaTime * 0.35f;
                progressFill.style.width = Length.Percent(progress * 100);
                yield return null;
            }

            yield return new WaitForSeconds(0.4f);
        }

        yield return new WaitForSeconds(0.8f);

        // Hide boot overlay
        bootOverlay.style.display = DisplayStyle.None;
        bootRoot.style.display = DisplayStyle.None;

        // Unlock desktop input
        var root = GetComponent<UIDocument>().rootVisualElement;
        root.pickingMode = PickingMode.Position;
    }
}
