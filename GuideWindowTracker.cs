using System;
using System.Collections.Generic;
using UnityEngine;

namespace AppraisalGuideOpener;

/// <summary>
/// Records which paper windows are open before a guide document is activated and
/// builds a close action for the window(s) that the activation opened.
/// </summary>
internal sealed class GuideWindowTracker
{
    private readonly Dictionary<Transform, bool> activeBefore = new Dictionary<Transform, bool>();

    internal GuideWindowTracker()
    {
        List<Transform> roots = PaperCanvasRoots();
        for (int i = 0; i < roots.Count; i++)
        {
            Transform[] transforms = roots[i].GetComponentsInChildren<Transform>(true);
            for (int j = 0; j < transforms.Length; j++)
            {
                activeBefore[transforms[j]] = transforms[j].gameObject.activeSelf;
            }
        }
    }

    internal Func<bool> FindOpenedWindows()
    {
        List<Transform> roots = PaperCanvasRoots();
        List<GameObject> opened = new List<GameObject>();

        for (int i = 0; i < roots.Count; i++)
        {
            Transform root = roots[i];
            Transform[] transforms = root.GetComponentsInChildren<Transform>(true);
            for (int j = 0; j < transforms.Length; j++)
            {
                Transform current = transforms[j];
                GameObject window = current.gameObject;
                if (!window.activeSelf || WasActive(current))
                {
                    continue;
                }

                // Only take the outermost newly active object of a branch; its
                // children were likely active already while the parent was hidden.
                Transform parent = current.parent;
                if (parent != null && parent != root && !WasActive(parent))
                {
                    continue;
                }

                opened.Add(window);
            }
        }

        if (opened.Count == 0)
        {
            return null;
        }

        return delegate
        {
            bool closedAny = false;
            for (int i = 0; i < opened.Count; i++)
            {
                GameObject window = opened[i];
                if (window != null && window.activeSelf)
                {
                    window.SetActive(value: false);
                    closedAny = true;
                }
            }

            return closedAny;
        };
    }

    private bool WasActive(Transform transform)
    {
        bool active;
        return activeBefore.TryGetValue(transform, out active) && active;
    }

    private static List<Transform> PaperCanvasRoots()
    {
        List<Transform> roots = new List<Transform>();
        if (StoreUIManager.Instance != null)
        {
            AddRoot(roots, StoreUIManager.Instance.paperUICanvasObject);
        }

        if (PaperUIManager.Instance != null)
        {
            AddRoot(roots, PaperUIManager.Instance.paperUIGroup);
        }

        // Mod-added books (PaperBookRegistry) are built under the custom "paper"
        // layer, which can sit outside the game's own paper canvas.
        if (CustomUIManager.Instance != null && CustomUIManager.HasLayer(CustomUIManager.LAYER_PAPER))
        {
            RectTransform paperRoot = CustomUIManager.Instance.GetLayerRoot(CustomUIManager.LAYER_PAPER);
            if (paperRoot != null)
            {
                AddRoot(roots, paperRoot.gameObject);
            }
        }

        return roots;
    }

    private static void AddRoot(List<Transform> roots, GameObject root)
    {
        if (root == null)
        {
            return;
        }

        AddRoot(roots, root.transform);
    }

    private static void AddRoot(List<Transform> roots, Transform root)
    {
        if (root == null)
        {
            return;
        }

        for (int i = 0; i < roots.Count; i++)
        {
            if (root == roots[i] || root.IsChildOf(roots[i]))
            {
                return;
            }
        }

        for (int i = roots.Count - 1; i >= 0; i--)
        {
            if (roots[i].IsChildOf(root))
            {
                roots.RemoveAt(i);
            }
        }

        roots.Add(root);
    }
}
