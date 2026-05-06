using UnityEngine;

/// <summary>
/// Заставляет этот трансформ следовать за костью внутри иерархии (по имени).
/// Удобно для FirePoint у конца посоха волшебника — анимация двигает руку,
/// FirePoint остаётся на кончике посоха.
/// </summary>
[DefaultExecutionOrder(100)]
public class FollowBone : MonoBehaviour
{
    [Header("Поиск кости")]
    [Tooltip("Корень модели, в котором искать кость. Если пусто — ищем во всём родителе.")]
    public Transform searchRoot;

    [Tooltip("Имя кости, к которой прикрепляемся (например, hand_r или Staff02Polyart).")]
    public string boneName = "Staff02Polyart";

    [Header("Смещение")]
    [Tooltip("Смещение относительно кости (в её локальных координатах).")]
    public Vector3 localOffset = new Vector3(0f, 1.2f, 0f);

    [Tooltip("Поворот относительно кости (Эйлеры).")]
    public Vector3 localRotation = Vector3.zero;

    [Header("Поведение")]
    [Tooltip("Если включено, привязывается к кости как родителю (один раз). Иначе следует за ней в LateUpdate.")]
    public bool parentToBone = false;

    Transform bone;

    void Start()
    {
        TryFindBone();
        if (parentToBone && bone != null)
        {
            transform.SetParent(bone, false);
            transform.localPosition = localOffset;
            transform.localRotation = Quaternion.Euler(localRotation);
        }
    }

    void LateUpdate()
    {
        if (parentToBone) return;
        if (bone == null) { TryFindBone(); if (bone == null) return; }

        transform.position = bone.TransformPoint(localOffset);
        transform.rotation = bone.rotation * Quaternion.Euler(localRotation);
    }

    void TryFindBone()
    {
        Transform root = searchRoot;
        if (root == null && transform.parent != null) root = transform.parent;
        if (root == null) return;

        bone = FindRecursive(root, boneName);
        if (bone == null)
            Debug.LogWarning($"[FollowBone] Кость '{boneName}' не найдена под '{root.name}'.");
    }

    static Transform FindRecursive(Transform t, string name)
    {
        if (t.name == name) return t;
        for (int i = 0; i < t.childCount; i++)
        {
            var found = FindRecursive(t.GetChild(i), name);
            if (found != null) return found;
        }
        return null;
    }
}
