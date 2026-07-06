using UnityEngine;

public class Player : MonoBehaviour
{
    // 移動速度を指定
    [SerializeField]
    [Tooltip("移動速度を指定")]
    private float speed = 2;
    // ジャンプ力を指定
    [SerializeField]
    [Tooltip("ジャンプ力を指定")]
    private Vector2 jumpForce = new(0, 6);
    // 側面衝突時のノックバック力を指定
    [SerializeField]
    [Tooltip("側面衝突時のノックバック力を指定")]
    private Vector2 knockBackForce = new(-16, 4);
    // 地面との交差判定用のチェッカーを指定します。
    [SerializeField]
    [Tooltip("地面との交差判定用のチェッカーを指定")]
    private BoxCaster2D groundChecker = null;
    // 壁との交差判定用のチェッカーを指定します。
    [SerializeField]
    [Tooltip("壁との交差判定用のチェッカーを指定")]
    private BoxCaster2D wallChecker = null;

    new Rigidbody2D rigidbody;

    void Start()
    {
        rigidbody = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        // 接地状態の場合
        if (groundChecker.IsCasted)
        {
            // ジャンプ
            if (Input.GetButtonDown("Jump"))
            {
                rigidbody.AddForce(jumpForce, ForceMode2D.Impulse);
            }

            // 等速度運動
            var velocity = rigidbody.linearVelocity;
            velocity.x = speed;
            rigidbody.linearVelocity = velocity;
        }
    }

    void FixedUpdate()
    {
        // 壁との衝突
        if (wallChecker.IsCasted)
        {
            // ノックバック
            rigidbody.AddForce(transform.TransformDirection(knockBackForce), ForceMode2D.Force);
        }
    }
}