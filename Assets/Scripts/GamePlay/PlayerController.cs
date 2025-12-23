using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using GamePlay;
public class PlayerController : MonoBehaviour
{
    private CharacterController controller;
    private Vector3 direction;
    public float forwardSpeed;
    private int desiredLane = 1;//0:left 1:middle 2:right
    public float laneDistance = 4;//the distance between two lanes
    public float maxSpeed;
    Animator animator;
    public float jumpForce;
    public float gravity = -20;
    public static int numberOfCoins = 0;
    public static bool isGameOver;
    public static AudioSource gameOverSound;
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

    // Start is called before the first frame update
    void Start()
    {
        
        controller = GetComponent<CharacterController>();
        animator = this.GetComponent<Animator>();
        isGameOver = false;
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
                initialSpeedWhenEnergyZero = forwardSpeed; // Mevcut hızı kaydet
                energyZeroReached = true;
            }
            
            // 3 saniye içinde yavaşla ve dur
            float timeSinceEnergyZero = Time.time - energyZeroTime;
            if (timeSinceEnergyZero >= 3f)
            {
                forwardSpeed = 0f; // 3 saniye sonra dur
                
                // Game over olduğunda pozisyonu kaydet (enerji 0 olduğunda)
                if (!isSleeping)
                {
                    PlayerManager.SaveGameOverPosition(transform.position);
                }
                
                // Uyuma animasyonunu oynat
                if (!isSleeping)
                {
                    animator.SetBool("isRunning", false);
                    animator.SetBool("isGameOver", false);
                    // Uyuma animasyonu için bir trigger veya bool kullan
                    // Animator'da "Sleep" veya "Sleeping" parametresi olmalı
                    if (animator.parameters.Length > 0)
                    {
                        // Önce "Sleep" parametresini kontrol et
                        bool hasSleepParam = false;
                        foreach (AnimatorControllerParameter param in animator.parameters)
                        {
                            if (param.name == "Sleep" || param.name == "Sleeping" || param.name == "isSleeping")
                            {
                                if (param.type == AnimatorControllerParameterType.Bool)
                                {
                                    animator.SetBool(param.name, true);
                                    hasSleepParam = true;
                                }
                                else if (param.type == AnimatorControllerParameterType.Trigger)
                                {
                                    animator.SetTrigger(param.name);
                                    hasSleepParam = true;
                                }
                                break;
                            }
                        }
                        // Eğer sleep parametresi yoksa, game over animasyonunu kullan
                        if (!hasSleepParam)
                        {
                            animator.SetBool("isGameOver", true);
                        }
                    }
                    else
                    {
                        animator.SetBool("isGameOver", true);
                    }
                    
                    isSleeping = true;
                    
                    // 1 saniye sonra game over ekranını aç
                    StartCoroutine(ShowGameOverAfterDelay(1f));
                }
            }
            else
            {
                // 3 saniye içinde yavaşla (başlangıç hızından 0'a)
                forwardSpeed = Mathf.Lerp(initialSpeedWhenEnergyZero, 0f, timeSinceEnergyZero / 3f);
            }
        }
        else
        {
            // Enerji varsa normal hızlanma
            energyZeroReached = false;
            energyZeroTime = -1f;
            isSleeping = false;
        if (forwardSpeed < maxSpeed)
            {
            forwardSpeed += 0.1f * Time.deltaTime;
            }
        }
       
        //Change to running animation if game started and character animation is not running.
        if (PlayerManager.isGameStarted && !animator.GetBool("isRunning"))
        {
            animator.SetBool("isRunning", true);
        }
        direction.z = forwardSpeed;
        if (controller.isGrounded)
        {
            if (gravity==-140)
            {
                gravity = -30;
                Roll();
            }
            if (SwipeManager.swipeUp)
            {
                Jump();
            }
            else if (SwipeManager.swipeDown)
            {
                Roll();
            }
        }else if(SwipeManager.swipeDown)
        {
            gravity = -140;
            ResetJumping();
            //direction.y = 0;
            
        }
        else
        {
            direction.y += gravity * Time.deltaTime;
        }
        //Gather the inputs on whict lane we should be
        if (SwipeManager.swipeRight)
        {
            desiredLane++;
            if (desiredLane == 3)
                desiredLane = 2;
        }
        if (SwipeManager.swipeLeft)
        {
            desiredLane--;
            if (desiredLane == -1)
                desiredLane = 0;
        }
        //Calculate where we should be in the future
        Vector3 targetPosition = transform.position.z * transform.forward + transform.position.y * transform.up;
        if (desiredLane == 0)
        {
            targetPosition += Vector3.left * laneDistance;
            CameraController.x = -2.5f;
        }
        else if (desiredLane == 2)
        {
            targetPosition += Vector3.right * laneDistance;
            CameraController.x = 2.5f;
        }else
        {
            CameraController.x = 0f;
        }
        if (transform.position == targetPosition)
        {
            return;
        }
        Vector3 diff = targetPosition - transform.position;

        //Move slowly
        Vector3 moveDir = diff.normalized * 15 * Time.deltaTime;
        if (moveDir.sqrMagnitude < diff.sqrMagnitude)
            controller.Move(moveDir);
        else
            controller.Move(diff);
    }
    private void FixedUpdate()
    {
        if (!PlayerManager.isGameStarted)
            return;
        controller.Move(direction * Time.deltaTime);
    }
    private void Jump()
    {
        animator.SetBool("isJumping", true);
        direction.y = jumpForce;
    }
    public void ResetJumping()
    {
        animator.SetBool("isJumping", false);
    }
    public void Roll()
    {
        //controller.center = new Vector3(0, 1f, 0);
        //controller.height = 1;
        animator.SetBool("isRunning", false);
        animator.SetBool("isRolling", true);
    }
    public void ResetRolling()
    {
        animator.SetBool("isRolling", false);
        //controller.center = new Vector3(0, 1f, 0);
        //controller.height = 1.5f;
    }
    private void OnControllerColliderHit(ControllerColliderHit hit)
    {
        if (hit.transform.tag == "Obstacle")
        {
            gameOverSound.Play();
            isGameOver = true;
            forwardSpeed=0;
            direction.z=0;
            //animator.SetBool("isRunning", false);
            //animator.SetBool("isGameOver", true);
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
        // Game over olduğunda pozisyonu kaydet
        PlayerManager.SaveGameOverPosition(transform.position);
        PlayerManager.gameOver = true;
    }
}