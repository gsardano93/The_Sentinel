using System.Collections;
using UnityEngine;
using TMPro;

public class TheSentinel : EnemyBase
{
    [SerializeField] string[] introMessages;
    [SerializeField] string[] closingMessages;
    [SerializeField] TextMeshProUGUI boxText;
    [SerializeField] GameObject bulletGranade;
    [SerializeField] Transform bulletGranadeSpawnPoint;
    [SerializeField] float groundLineCheck;
    [SerializeField] LayerMask whatIsGround;
    [SerializeField] GameObject rescueShip;
    [SerializeField] Transform healthBarUI;
    [SerializeField] RectTransform healthBarFillAmount;
    bool isGrounded;
    float moveTimeRescueShip = 5f;
    bool isTyping;
    float timerTyping;
    float timeBetweenStates = 2f;
    bool introHasStarted;
    float horizontalTimer;
    float stateTimer;
    bool isStop = true;
    bool animPlayed;
    int horizontalAttackCounter = 3;
    bool readyToFight;
    bool isInSecondPhase;
    bool hasTrhownGranadeOnRun = false;
    enum State
    {
        Idle,
        HorizontalAttack,
        VerticalAttack,
        ThrowGranade,
        Defeated
    }
    State state;
    State lastActionPerformed;
    protected override void Awake()
    {
        base.Awake();
        animator = GetComponentInChildren<Animator>();
    }
    protected override void Start()
    {
        base.Start();
        state = State.Idle;
    }
    void Update()
    {

        switch (state)
        {
            case State.Idle:
                Idle();
                break;
            case State.HorizontalAttack:
                HorizontalAttack();
                break;
            case State.VerticalAttack:
                VerticalAttack();
                break;
            case State.ThrowGranade:
                ThrowGranade();
                break;
            case State.Defeated:
                Defeated();
                break;
        }


        if (DialogManager.IsTyping())
        {
            timerTyping += Time.deltaTime;
            if (timerTyping > 0.1f)
            {
                AudioManager.Instance.PlayNeutralClick();
                timerTyping = 0;
            }
        }
    }

    private void Defeated()
    {
        rb.velocity = new Vector2(0, rb.velocity.y);
    }

    private void Idle()
    {
        if (PlayerMovement.Instance == null)
            return;
        if (readyToFight)
        {
            stateTimer += Time.deltaTime;
            if (stateTimer > timeBetweenStates)
            {
                stateTimer = 0;
                state = SelectState();
                lastActionPerformed = state;
            }
        }
    }
    public void StartIntro()
    {
        StartCoroutine(IntroRoutine());
    }
    private void ThrowGranade()
    {
        animator.SetTrigger("ThrowGranade");
        Invoke(nameof(InstantiateGranade), 0.1f);
        state = State.Idle;
    }
    private void InstantiateGranade()
    {
        Instantiate(bulletGranade, bulletGranadeSpawnPoint.position, Quaternion.identity);
    }

    private void VerticalAttack()
    {
        CollisionChecks();
        float fallSpeed = -12f;
        rb.velocity = new Vector2(0, fallSpeed);
        animator.SetBool("IsFalling", true);
        if (isGrounded)
        {
            rb.velocity = Vector2.zero;
            animator.SetBool("IsFalling", false);
            animator.SetTrigger("VerticalAttack");
            AudioManager.Instance.PlaySwordSound2();
            state = State.Idle;
        }
    }

    private void HorizontalAttack()
    {
        if (horizontalAttackCounter == 2 && !hasTrhownGranadeOnRun)
        {
            ThrowGranadeOnRun();

        }
        animator.SetBool("IsCharging", isStop);
        if (transform.position.x < WaveManager.Instance.GetMinBoundary().x + 1.5)
        {
            Flip();
            transform.position = new Vector2(WaveManager.Instance.GetMinBoundary().x + 2.75f,
            transform.position.y);
            isStop = true;
            if (horizontalAttackCounter == 0)
            {
                horizontalAttackCounter = 3;
                hasTrhownGranadeOnRun = false;
                state = State.Idle;
            }
        }
        if (transform.position.x > WaveManager.Instance.GetMaxBoundary().x - 1.5)
        {
            Flip();
            transform.position = new Vector2(WaveManager.Instance.GetMaxBoundary().x - 2.75f,
            transform.position.y);
            isStop = true;
            if (horizontalAttackCounter == 0)
            {
                horizontalAttackCounter = 3;
                hasTrhownGranadeOnRun = false;
                state = State.Idle;
            }
        }

        if (isStop)
        {
            animPlayed = false;
            rb.velocity = Vector2.zero;
            horizontalTimer += Time.deltaTime;
            if (horizontalTimer > 1f)
            {
                isStop = false;
                horizontalTimer = 0;
            }
        }
        else
        {
            if (animPlayed == false)
            {
                animator.SetTrigger("HorizontalAttack");
                AudioManager.Instance.PlaySwordSound();
                animPlayed = true;
                horizontalAttackCounter--;
            }
            rb.velocity = new Vector2(-speed * transform.localScale.x, rb.velocity.y);

        }
    }

    private void ThrowGranadeOnRun()
    {
        if (!isInSecondPhase) return;
        float midLane = (WaveManager.Instance.GetMaxBoundary().x + WaveManager.Instance.GetMinBoundary().x) / 2;
        if ((transform.localScale.x == 1 && transform.position.x < midLane) || (transform.localScale.x == -1 && transform.position.x > midLane))
        {
            InstantiateGranade();
            hasTrhownGranadeOnRun = true;
        }
    }
    private void CollisionChecks()
    {
        isGrounded = Physics2D.Raycast(transform.position + new Vector3(2 * transform.localScale.x, 0, 0), Vector2.down, groundLineCheck, whatIsGround);
    }
    public override void TakeDamage(int damage)
    {
        if (!readyToFight)
            return;
        hitPoints -= damage;
        if (hitPoints < hitPointsMax / 2 && !isInSecondPhase)
        {
            isInSecondPhase = true;
            timeBetweenStates /= 3;
            speed *= 1.8f;
        }
        float ratio = (float)hitPoints / hitPointsMax;
        healthBarFillAmount.localScale = new Vector3(ratio, 1, 1);
        if (hitPoints <= 0)
        {
            GameManager.Instance.IncreaseScore(score);
            state = State.Defeated;
            GetComponent<BoxCollider2D>().enabled = false;
            StartCoroutine(EndRoutine());
        }
    }
    IEnumerator EndRoutine()
    {
        StartCoroutine(AudioManager.Instance.FadeOutTrackRoutine());
        animator.SetBool("IsDefeated", true);
        healthBarUI.gameObject.SetActive(false);
        yield return StartCoroutine(DialogManager.PerformLines(closingMessages, boxText));
        yield return new WaitForSeconds(2f);
        animator.SetBool("IsDefeated", false);
        animator.SetBool("IsDead", true);
        Vector2 rescueShipDestination = new Vector2(
           (WaveManager.Instance.GetMaxBoundary().x + WaveManager.Instance.GetMinBoundary().x) / 2,
           ((WaveManager.Instance.GetMaxBoundary().y + WaveManager.Instance.GetMinBoundary().y) / 2) + 3f
           );
        float elapsedTime = 0;
        Vector3 rescueShipStartPosition = rescueShip.transform.position;
        while (elapsedTime < moveTimeRescueShip)
        {
            elapsedTime += Time.deltaTime;
            rescueShip.transform.position = Vector2.Lerp(rescueShipStartPosition, rescueShipDestination, elapsedTime / moveTimeRescueShip);
            yield return null;
        }
        StoryManager storyManager = FindObjectOfType<StoryManager>();
        storyManager.PlayOutro();

    }
    IEnumerator IntroRoutine()
    {
        introHasStarted = true;
        StartCoroutine(AudioManager.Instance.FadeOutTrackRoutine());
        yield return StartCoroutine(DialogManager.PerformLines(introMessages, boxText));
        StartCoroutine(AudioManager.Instance.FadeInTrackRoutine(AudioManager.Instance.GetBossTheme()));
        WaveManager.Instance.EnterEncounter();
        WaveManager.Instance.SetEncounter(true);
        readyToFight = true;
        healthBarUI.gameObject.SetActive(true);

    }
    private State SelectState()
    {
        float distanceFromPlayer;
        if (PlayerMovement.Instance.transform.position != null)
            distanceFromPlayer = Vector2.Distance(transform.position, PlayerMovement.Instance.transform.position);
        else
            distanceFromPlayer = 0;
        if (lastActionPerformed == State.VerticalAttack)
            return State.ThrowGranade;
        if (distanceFromPlayer >= 7f)
            return State.HorizontalAttack;

        if (distanceFromPlayer < 7f)
        {
            transform.position = PlayerMovement.Instance.transform.position + new Vector3(0, 10f, 0);
            return State.VerticalAttack;
        }
        return State.Idle;
    }

    private void Flip()
    {
        RectTransform canvasRectTransform = GetComponentInChildren<RectTransform>();
        canvasRectTransform.localScale = new Vector3(-canvasRectTransform.localScale.x, 1, 1);
        transform.localScale = new Vector3(-transform.localScale.x, 1, 1);
    }
    private void OnDrawGizmos()
    {
        Gizmos.DrawLine(transform.position + new Vector3(2 * transform.localScale.x, 0, 0), transform.position + new Vector3(2 * transform.localScale.x, 0, 0) + new Vector3(0, -groundLineCheck));
    }
}
