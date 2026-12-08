using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class Movement : MonoBehaviour
{
    const float MOVING_SPEED_PART = 0.3f;

    public Transform feet;
    public float groundRadius = 0.2f;
    public LayerMask groundMask;

    public Animator anim;
    public Animator gateAnimator;

    public TextMeshProUGUI coinText;
    public TextMeshProUGUI winPanel;
    public TextMeshProUGUI timerText;
    public float messageTime = 2f;

    Rigidbody rb;
    Shooter shooter;
    PlayerLook look;
    PlayerStats stats;
    Coroutine messageRoutine;
    Vector2 move;
    int totalCoins;
    bool grounded;
    bool gameOver;
    float fallSpeed;

    public int CoinsCollected { get; private set; }
    public float TimeLeft { get; private set; }

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        rb.interpolation = RigidbodyInterpolation.Interpolate;
        shooter = GetComponent<Shooter>();
        look = GetComponent<PlayerLook>();
        if (look == null) look = gameObject.AddComponent<PlayerLook>();
        stats = GameConfig.Instance.player;
    }

    void Start()
    {
        totalCoins = GameObject.FindGameObjectsWithTag("Coin").Length;
        LevelData level = LevelRunner.Active != null ? LevelRunner.Active.Level : null;
        TimeLeft = level != null ? level.timeLimit : GameConfig.Instance.fallbackTimeLimit;
        winPanel.text = "";
        ShowCoins();
    }

    // PlayerInput sends these messages. Move and fire are read directly in Update.
    public void OnMove(InputValue value) { }
    public void OnFire() { }

    public void OnJump()
    {
        if (gameOver || PauseMenu.IsPaused || !grounded || rb.linearVelocity.y > 0.1f) return;

        rb.linearVelocity = new Vector3(rb.linearVelocity.x, 0f, rb.linearVelocity.z);
        rb.AddForce(Vector3.up * stats.jumpImpulse, ForceMode.Impulse);
        Sfx.Play(SoundEvent.Jump);
        Fx.Burst(FxEvent.JumpDust, feet.position);
    }

    void Update()
    {
        if (gameOver || PauseMenu.IsPaused) return;

        move = ReadMove();
        bool wasGrounded = grounded;
        grounded = Physics.CheckSphere(feet.position, groundRadius, groundMask);
        TrackLanding(wasGrounded);

        float speed = new Vector3(rb.linearVelocity.x, 0f, rb.linearVelocity.z).magnitude;
        anim.SetFloat("Speed", speed);
        anim.SetBool("Grounded", grounded);

        TickTimer();

        if (shooter != null)
        {
            shooter.SetMotion(speed > stats.moveSpeed * MOVING_SPEED_PART, grounded);
            if (IsFireHeld()) shooter.TryShoot();
        }

        if (transform.position.y < stats.fallKillY)
        {
            Sfx.Play(SoundEvent.Lose);
            Restart();
        }
    }

    void FixedUpdate()
    {
        if (gameOver) return;

        Quaternion body = Quaternion.Euler(0f, look.Yaw, 0f);
        rb.MoveRotation(body);

        float forwardSpeed = move.y >= 0f ? stats.moveSpeed : stats.moveSpeed * stats.backwardSpeedFactor;
        Vector3 target = body * new Vector3(move.x * stats.moveSpeed * stats.strafeSpeedFactor, 0f, move.y * forwardSpeed);
        Vector3 current = new Vector3(rb.linearVelocity.x, 0f, rb.linearVelocity.z);
        Vector3 horizontal = Vector3.Lerp(current, target, grounded ? 1f : stats.airControl);
        rb.linearVelocity = new Vector3(horizontal.x, rb.linearVelocity.y, horizontal.z);
    }

    static Vector2 ReadMove()
    {
        Vector2 m = Vector2.zero;
        Keyboard k = Keyboard.current;
        if (k != null)
        {
            if (k.wKey.isPressed || k.upArrowKey.isPressed) m.y += 1f;
            if (k.sKey.isPressed || k.downArrowKey.isPressed) m.y -= 1f;
            if (k.dKey.isPressed || k.rightArrowKey.isPressed) m.x += 1f;
            if (k.aKey.isPressed || k.leftArrowKey.isPressed) m.x -= 1f;
        }
        foreach (Gamepad gp in Gamepad.all)
        {
            Vector2 stick = gp.leftStick.ReadValue();
            if (stick.sqrMagnitude > m.sqrMagnitude) m = stick;
        }
        return Vector2.ClampMagnitude(m, 1f);
    }

    static bool IsFireHeld()
    {
        foreach (Gamepad gp in Gamepad.all)
            if (gp.buttonWest.isPressed || gp.rightTrigger.isPressed) return true;
        if (Keyboard.current != null && Keyboard.current.xKey.isPressed) return true;

        Mouse mouse = Mouse.current;
        if (mouse == null) return false;
        bool cursorLocked = Cursor.lockState == CursorLockMode.Locked;
        return mouse.rightButton.isPressed || (cursorLocked && mouse.leftButton.isPressed);
    }

    void TickTimer()
    {
        TimeLeft = Mathf.Max(0f, TimeLeft - Time.deltaTime);
        timerText.text = Loc.Format("lbl_time", "Time: {0}", Mathf.CeilToInt(TimeLeft));
        if (TimeLeft > 0f) return;

        EndGame(Loc.Get("msg_time_up", "Time's up!"));
        Sfx.Play(SoundEvent.Lose);
        Invoke(nameof(Restart), stats.gameOverDelay);
    }

    void TrackLanding(bool wasGrounded)
    {
        if (!grounded)
        {
            fallSpeed = Mathf.Max(fallSpeed, -rb.linearVelocity.y);
            return;
        }
        if (!wasGrounded) Fx.Landed(feet.position, fallSpeed);
        fallSpeed = 0f;
    }

    void OnTriggerEnter(Collider other)
    {
        if (gameOver) return;
        if (other.CompareTag("Coin")) CollectCoin(other.gameObject);
        else if (other.CompareTag("Exit")) TryExit();
    }

    void CollectCoin(GameObject coin)
    {
        Fx.Burst(FxEvent.Pickup, coin.transform.position);
        Destroy(coin);
        CoinsCollected++;
        ShowCoins();
        Sfx.Play(SoundEvent.Pickup);

        if (CoinsCollected >= totalCoins && gateAnimator != null)
            gateAnimator.SetBool("Open", true);
    }

    void TryExit()
    {
        if (CoinsCollected < totalCoins) { ShowMessage(Loc.Get("msg_collect_coins_first", "Collect all the coins first!")); return; }

        if (LevelRunner.Active != null) LevelRunner.Active.OnExitReached();
        else SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
    }

    void OnCollisionEnter(Collision other)
    {
        if (gameOver || !other.gameObject.CompareTag("Enemy")) return;

        EndGame(Loc.Get("msg_game_over", "Game Over!"));
        Sfx.Play(SoundEvent.PlayerDeath);
        Sfx.Play(SoundEvent.Lose);
        Invoke(nameof(Restart), stats.gameOverDelay);
    }

    void EndGame(string message)
    {
        gameOver = true;
        winPanel.text = message;
        rb.linearVelocity = Vector3.zero;
        anim.SetFloat("Speed", 0f);
        anim.SetBool("Grounded", true);
    }

    void Restart() => SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);

    void ShowCoins() => coinText.text = Loc.Format("lbl_coins", "Coins: {0} / {1}", CoinsCollected, totalCoins);

    public void ShowMessage(string message)
    {
        if (gameOver) return;
        if (messageRoutine != null) StopCoroutine(messageRoutine);
        messageRoutine = StartCoroutine(MessageRoutine(message));
    }

    public void ShowResult(string message)
    {
        if (messageRoutine != null) StopCoroutine(messageRoutine);
        EndGame(message);
    }

    IEnumerator MessageRoutine(string message)
    {
        winPanel.text = message;
        yield return new WaitForSeconds(messageTime);
        if (!gameOver) winPanel.text = "";
    }

    public void GoToMenu() => LevelFlow.ToMenu();

    void OnDrawGizmosSelected()
    {
        if (feet == null) return;
        Gizmos.color = grounded ? Color.green : Color.red;
        Gizmos.DrawWireSphere(feet.position, groundRadius);
    }
}
