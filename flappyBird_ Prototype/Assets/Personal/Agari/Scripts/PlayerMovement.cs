using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private float horizontalSpeed = 5.0f; //右へ進む速さ
    [SerializeField] private float jumpPower = 5f; //羽ばたいたときの上向きの速さ
    [SerializeField] private float maxFallSpeed = 6f; //落ちる速さの上限
    [SerializeField] private float snap = 1.7f; //全体のきびきび感（重力と速さの倍率）

    private Rigidbody2D rb;
    private bool isJump = false; //スペースが押されたことを FixedUpdate へ伝える

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.freezeRotation = true; //鳥が回転しないようにする
        rb.interpolation = RigidbodyInterpolation2D.Interpolate; //物理の動きを滑らかに見せる
        rb.gravityScale = snap * snap;
        rb.linearDamping = 0f;
    }

    private void Update()
    {
        if (Keyboard.current == null)
        {
            return; //キーボードが無いとき（バッチ実行など）は何もしない
        }
        if (Keyboard.current.spaceKey.wasPressedThisFrame)
        {
            isJump = true; //押された瞬間はフレームごとにしか分からないので、覚えておく
        }
    }

    private void FixedUpdate()
    {
        float verticalSpeed = rb.linearVelocity.y;

        if (isJump)
        {
            verticalSpeed = jumpPower * snap;
            isJump = false;
        }

        if (verticalSpeed < -maxFallSpeed * snap)
        {
            verticalSpeed = -maxFallSpeed * snap; //落ちすぎないように止める
        }

        rb.linearVelocity = new Vector3(horizontalSpeed, verticalSpeed, 0); //横は一定、縦だけ変える
    }
}
