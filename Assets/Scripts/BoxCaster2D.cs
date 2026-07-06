using UnityEngine;

// 指定した判定対象のコライダーと交差しているかを判定する機能を提供します。
public class BoxCaster2D : MonoBehaviour
{
    // ボックスの中心座標を指定します。
    [SerializeField]
    [Tooltip("ボックスの中心座標を指定します。")]
    private Vector2 offset = new(0, 0);
    // ボックスのサイズを指定します。
    [SerializeField]
    [Tooltip("ボックスのサイズを指定します。")]
    private Vector2 size = new(1, 1);
    // 判定対象のレイヤーを指定します。
    [SerializeField]
    [Tooltip("判定対象のレイヤーを指定します。")]
    private LayerMask targetLayers = default;

    // 判定対象と交差している場合はtrue、空中にいる場合はfalse
    public bool IsCasted { get; private set; } = false;

    // 固定フレームレートで呼び出される更新処理です。
    void FixedUpdate()
    {
        // 交差判定用のポイントを設定
        var point = transform.TransformPoint(offset);
        // Transform.lossyScale をかけあわせてサイズを計算
        var size = this.size;
        size.x *= transform.lossyScale.x;
        size.y *= transform.lossyScale.y;
        // 交差を判定
        IsCasted = Physics2D.OverlapBox(
            point, size, transform.eulerAngles.z, targetLayers);
    }

    // Unityエディター上で常時描画するギズモを記述します。
    private void OnDrawGizmos()
    {
        // 交差判定用のポイントを設定
        var halfSize = size / 2;
        var centerPoints = new Vector3[] {
            offset + new Vector2(-halfSize.x, +halfSize.y), // 左上
            offset + new Vector2(+halfSize.x, +halfSize.y), // 右上
            offset + new Vector2(+halfSize.x, -halfSize.y), // 右下
            offset + new Vector2(-halfSize.x, -halfSize.y), // 左下
        };
        transform.TransformPoints(centerPoints);
        // 判定ラインを描画
        Gizmos.color = Color.yellow;
        Gizmos.DrawLineStrip(centerPoints, true);
    }
}
