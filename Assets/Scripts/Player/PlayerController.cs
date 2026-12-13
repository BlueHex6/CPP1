using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D), typeof(SpriteRenderer), typeof(BoxCollider2D))]
[RequireComponent(typeof(Animator), typeof(GroundCheck))]
public class PlayerController : MonoBehaviour
{
    #region Tunable Parameters
    public float moveSpeed = 5f;
    public float jumpForce = 5f;
    public int maxJumps = 2;
    public float initialPowerUpDuration = 5.0f;
    #endregion

    #region Getters and Setters

   

    #endregion

    //C++ style getter/setter
    //public void SetLives(int lifeValue)
    //{
    //    if (lifeValue > maxLives)
    //    {
    //        lives = maxLives;
    //    }
    //    else if (liveValue < 0)
    //    {
    //        lives = 0;
    //        //gameover would go here
    //    }
    //    else if (lives > lifeValue)
    //    {
    //        lives = lifeValue;
    //        //we lost a life - respawn....
    //    }
    //}

    //public int GetLives()
    //{
    //    return lives;
    //}

    #region Component References
    private Rigidbody2D rb;
    private SpriteRenderer sr;
    private BoxCollider2D bc;
    private Animator anim;
    private GroundCheck gndChk;
    #endregion

    #region Properties
    private int currentJumps = 0;
    private float currentPowerupDuration = 0;
    private float initialJumpForce;
    private Coroutine jumpForceCoroutine = null;
    #endregion

    Shoot shoot;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();
        bc = GetComponent<BoxCollider2D>();
        anim = GetComponent<Animator>();

        gndChk = GetComponent<GroundCheck>();
        gndChk.Init(bc, rb);

        rb.sleepMode = RigidbodySleepMode2D.NeverSleep;
        initialJumpForce = jumpForce;
    }

    // Update is called once per frame
    void Update()
    {
        gndChk.CheckGround();
        
        //collect inputs for current frame
        //bool upPressed = Input.GetAxisRaw("Vertical") > 0f;
        float moveX = Input.GetAxisRaw("Horizontal");
        bool jumpPresssed = Input.GetButtonDown("Jump");
        bool fireInput = Input.GetButtonDown("Fire1");


        //apply mechanics based on inputs
        rb.linearVelocityX = moveX * moveSpeed;

        if (jumpPresssed && currentJumps < maxJumps)
        {
            currentJumps++;
            gndChk.SetGroundAfterJump();
            rb.linearVelocityY = 0f;
            rb.AddForceY(jumpForce, ForceMode2D.Impulse);
            AudioPlayback.Instance.RequestOneShotSound(AudioPlayback.Instance.jumpSound, gameObject, AudioPlayback.Instance.sfxMixer);
        }



        if (moveX != 0f) SpriteFlip(moveX);
        if (gndChk.isGrounded) currentJumps = 0;

        // Update animator parameters
        anim.SetBool("isGrounded", gndChk.isGrounded);
        anim.SetFloat("moveX", Mathf.Abs(moveX));
        if (fireInput)
        {
            anim.SetTrigger("attack");
            AudioPlayback.Instance.RequestOneShotSound(AudioPlayback.Instance.fireSound, gameObject, AudioPlayback.Instance.sfxMixer);
        }
        anim.SetInteger("currentJumps", currentJumps);
    }

    void SpriteFlip(float moveX) => sr.flipX = (moveX < 0f);
    //{
    //    if (sr.flipX && moveX > 0f || !sr.flipX && moveX< 0f)
    //    {
    //        sr.flipX = ! X;
    //    }
    //}

    public void JumpForceChange()
    {
        if (jumpForceCoroutine != null)
        {
            StopCoroutine(jumpForceCoroutine);
            jumpForceCoroutine = null;
            jumpForce = initialJumpForce;
        }
        jumpForceCoroutine = StartCoroutine(JumpForceChangeCoroutine());
        AudioPlayback.Instance.RequestOneShotSound(AudioPlayback.Instance.powerup, gameObject, AudioPlayback.Instance.sfxMixer);
    }

    IEnumerator JumpForceChangeCoroutine()
    {
        currentPowerupDuration = initialPowerUpDuration + currentPowerupDuration;
        jumpForce = 15;

        while(currentPowerupDuration > 0)
        {
            currentPowerupDuration -= Time.deltaTime;
            Debug.Log($"Jump Powerup time remaining {currentPowerupDuration}");
            yield return null;
        }

        jumpForce = initialJumpForce;
        jumpForceCoroutine = null;
        currentPowerupDuration = 0f;
    }
}
