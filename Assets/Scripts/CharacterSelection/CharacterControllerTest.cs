using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using GamePlay;
[System.Serializable]
public enum SIDE {Left,Mid,Right}
public class CharacterControllerTest : MonoBehaviour
{
    [HideInInspector]
    public bool SwipeLeft, SwipeRight, SwipeUp, SwipeDown;
    public SIDE m_Side = SIDE.Mid;
    public float XValue = 3f;
    public float SpeedDodge;
    public float JumpPower = 7f;
    public float ForwardSpeed = 7f;
    public static bool isGameOver;
    public float maxSpeed=40f;
    public AudioSource dodgeSound, failSound, jumpSound, playSound;
    //public CharacterController m_flying_object;


    float NewXPos = 0f;
    float x;
    float y;
    float ColCenterY;
    float ColHeight;
    bool InJump;
    bool InRoll;
    private float energyZeroTime = -1f; // Enerji 0 olduğu zaman
    private bool energyZeroReached = false; // Enerji 0'a ulaşıldı mı?
    private float initialSpeedWhenEnergyZero = 0f; // Enerji 0 olduğunda mevcut hız
    private bool isSleeping = false; // Uyuma animasyonu oynatıldı mı?
    
    // Continue için durumu sıfırla
    public void ResetEnergyZeroState()
    {
        energyZeroReached = false;
        energyZeroTime = -1f;
        isSleeping = false;
        initialSpeedWhenEnergyZero = 0f;
    }

    CharacterController m_char;
    Animator m_Animator;
    
    void Awake()
    {
        // Awake'te tüm AudioSource'ları durdur (Play On Awake ile çalmış olabilirler)
        if (dodgeSound != null)
        {
            dodgeSound.playOnAwake = false;
            dodgeSound.Stop();
        }
        if (failSound != null)
        {
            failSound.playOnAwake = false;
            failSound.Stop();
        }
        if (jumpSound != null)
        {
            jumpSound.playOnAwake = false;
            jumpSound.Stop();
        }
        if (playSound != null)
        {
            playSound.playOnAwake = false;
            playSound.Stop();
        }
    }
    
    // Start is called before the first frame update
    void Start()
    {
        // Tüm AudioSource'ları durdur (Play On Awake ile çalmış olabilirler)
        if (dodgeSound != null)
        {
            dodgeSound.playOnAwake = false;
            dodgeSound.Stop();
        }
        if (failSound != null)
        {
            failSound.playOnAwake = false;
            failSound.Stop();
        }
        if (jumpSound != null)
        {
            jumpSound.playOnAwake = false;
            jumpSound.Stop();
        }
        
        // Sadece playSound'u çal
        if (playSound != null)
        {
            playSound.playOnAwake = false; // Manuel kontrol için
            playSound.Stop(); // Önce durdur
            playSound.Play();
            playSound.volume = 0.2f;
        }
        
        isGameOver = false;
        m_char = GetComponent<CharacterController>();

        ColHeight = m_char.height;
        ColCenterY = m_char.center.y;
        m_Animator = GetComponent<Animator>();
        transform.position = Vector3.zero;
    }

    // Update is called once per frame
    void Update()
    {
        
        if (!PlayerManager.isGameStarted)
            return;
        if (isGameOver)
            return;
        //Increase speed (enerji 0 ise yavaşla)
        if (PlayerManager.energy <= 0)
        {
            // Enerji 0 olduğu zamanı kaydet
            if (!energyZeroReached)
            {
                energyZeroTime = Time.time;
                initialSpeedWhenEnergyZero = ForwardSpeed; // Mevcut hızı kaydet
                energyZeroReached = true;
            }
            
            // 3 saniye içinde yavaşla ve dur
            float timeSinceEnergyZero = Time.time - energyZeroTime;
            if (timeSinceEnergyZero >= 3f)
            {
                ForwardSpeed = 0f; // 3 saniye sonra dur
                
                // Game over olduğunda pozisyonu kaydet (enerji 0 olduğunda)
                if (!isSleeping)
                {
                    PlayerManager.SaveGameOverPosition(transform.position);
                }
                
                // Uyuma animasyonunu oynat
                if (!isSleeping)
                {
                    m_Animator.SetBool("isRunning", false);
                    m_Animator.SetBool("isGameOver", false);
                    // Uyuma animasyonu için bir trigger veya bool kullan
                    // Animator'da "Sleep" veya "Sleeping" parametresi olmalı
                    if (m_Animator.parameters.Length > 0)
                    {
                        // Önce "Sleep" parametresini kontrol et
                        bool hasSleepParam = false;
                        foreach (AnimatorControllerParameter param in m_Animator.parameters)
                        {
                            if (param.name == "Sleep" || param.name == "Sleeping" || param.name == "isSleeping")
                            {
                                if (param.type == AnimatorControllerParameterType.Bool)
                                {
                                    m_Animator.SetBool(param.name, true);
                                    hasSleepParam = true;
                                }
                                else if (param.type == AnimatorControllerParameterType.Trigger)
                                {
                                    m_Animator.SetTrigger(param.name);
                                    hasSleepParam = true;
                                }
                                break;
                            }
                        }
                        // Eğer sleep parametresi yoksa, game over animasyonunu kullan
                        if (!hasSleepParam)
                        {
                            m_Animator.SetBool("isGameOver", true);
                        }
                    }
                    else
                    {
                        m_Animator.SetBool("isGameOver", true);
                    }
                    
                    isSleeping = true;
                    
                    // 1 saniye sonra game over ekranını aç
                    StartCoroutine(ShowGameOverAfterDelay(1f));
                }
            }
            else
            {
                // 3 saniye içinde yavaşla (başlangıç hızından 0'a)
                ForwardSpeed = Mathf.Lerp(initialSpeedWhenEnergyZero, 0f, timeSinceEnergyZero / 3f);
            }
        }
        else
        {
            // Enerji varsa normal hızlanma
            energyZeroReached = false;
            energyZeroTime = -1f;
            isSleeping = false;
            if (ForwardSpeed < maxSpeed)
            {
                ForwardSpeed += 0.2f*Time.deltaTime;
            }
        }

        //Change to running animation if game started and character animation is not running.
        if (PlayerManager.isGameStarted && !m_Animator.GetBool("isRunning"))
        {
            m_Animator.SetBool("isRunning", true);
        }

        SwipeLeft = SwipeManager.swipeLeft;
        SwipeRight = SwipeManager.swipeRight;
        SwipeUp = SwipeManager.swipeUp;
        SwipeDown = SwipeManager.swipeDown;

        if (SwipeLeft && !InRoll)
        {
            dodgeSound.Play();
            if (m_Side == SIDE.Mid)
            {
                NewXPos = -XValue;
                m_Side = SIDE.Left;
                //m_Animator.Play("RunLeft");

            }else if (m_Side==SIDE.Right)
            {
                NewXPos = 0;
                m_Side = SIDE.Mid;
                //m_Animator.Play("RunLeft");
            }
        }else if (SwipeRight && !InRoll)
        {
            dodgeSound.Play();
            if (m_Side == SIDE.Mid)
            {
                NewXPos = XValue;
                m_Side = SIDE.Right;
                //m_Animator.Play("RunRight");

            }
            else if (m_Side==SIDE.Left)
            {
                NewXPos = 0;
                m_Side = SIDE.Mid;
                //m_Animator.Play("RunRight");
            }
        }
        Vector3 moveVector = new Vector3(x-transform.position.x,y*Time.deltaTime, ForwardSpeed*Time.deltaTime);
        x = Mathf.Lerp(x, NewXPos, Time.deltaTime * SpeedDodge);
        m_char.Move(moveVector);

        //Vector3 moveVectorFlyingObject = new Vector3(x - transform.position.x, y * Time.deltaTime, ForwardSpeed * Time.deltaTime);
        //m_flying_object.Move(moveVectorFlyingObject);

        Jump();
        Roll();
    }


    public void Jump() {
        if (m_char.isGrounded) {

            if (m_Animator.GetCurrentAnimatorStateInfo(0).IsName("Falling"))
            {
                m_Animator.Play("Landing");
                InJump = false;
            }
            if (SwipeUp)
            {
                jumpSound.Play();
                y = JumpPower; // Tam zıplama gücü
                m_Animator.CrossFadeInFixedTime("Jump",0.1f);
                InJump = true;
            }
        }
        else
        {
            // Dengeli düşüş hızı (çok hızlı düşmeyi önlemek için)
            y -= JumpPower * 3.0f * Time.deltaTime;
            if (m_char.velocity.y<-0.1f && InJump)
            {
                m_Animator.Play("Falling");
            }
        }
    }


    internal float RollCounter;

    public void Roll() {
        RollCounter -= Time.deltaTime;
        if (RollCounter<=0f)
        {
            RollCounter = 0f;
            m_char.center = new Vector3(0, ColCenterY, 0);
            m_char.height = ColHeight;
            InRoll = false;
        }
       
        if (SwipeDown)
        {
            RollCounter = 0.2f;
            y -= 10f;
            m_char.center = new Vector3(0,ColCenterY/2f,0);
            m_char.height = ColHeight/2f;
            m_Animator.CrossFadeInFixedTime("Rolling", 0.1f);
            InRoll = true;
            InJump = false;
        }

    }


    private void FixedUpdate()
    {
        if (!PlayerManager.isGameStarted)
            return;
    }
    private void OnControllerColliderHit(ControllerColliderHit hit)
    {
        if (hit.transform.tag == "Obstacle")
        {
            isGameOver = true;
            ForwardSpeed = 0;
            //direction.z = 0;
            m_Animator.SetBool("isRunning", false);
            m_Animator.SetBool("isGameOver", true);
            // Game over olduğunda pozisyonu kaydet
            PlayerManager.SaveGameOverPosition(transform.position);
            PlayerManager.gameOver = true;
        }
    }
    
    IEnumerator ShowGameOverAfterDelay(float delay)
    {
        yield return new WaitForSeconds(delay);
        // Game over olduğunda pozisyonu kaydet
        PlayerManager.SaveGameOverPosition(transform.position);
        PlayerManager.gameOver = true;
    }
    //Triggered from inside the animation.
    public void GameOver()
    {
        failSound.Play();
        // Game over olduğunda pozisyonu kaydet
        PlayerManager.SaveGameOverPosition(transform.position);
        PlayerManager.gameOver = true;
    }
}
