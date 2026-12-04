using System.Collections;
using System.Collections.Generic;
using Unity.Mathematics;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;

public class Player : MonoBehaviour
{
    public float speed = 1.0f;
    public int coconuts = 0;
    private Rigidbody rb;
    private Vector3 moveDir;
    private coconutspawner spawner;
    public int coconutsToWin = 10;
    public GameObject winText;
    public GameObject loseText;
    public GameObject playAgainButton;
    public Material ColorGrading;
    public Text CoconutCounter;
    public float maxHealth = 100.0f;
    private float health;
    private float vignetteAmount = 0.0f;
    public float vignetteSpeed = 5;
    public float vignetteDrainSpeed = 1;
    public GameObject leftFootPrint;
    public GameObject rightFootPrint;
    private bool stepLeft = true;
    public RawImage[] HP_UI;
    private int leavefootprint;
    public Material IslandMat;
    public GameObject PickUpParticles;
    // Start is called before the first frame update
    void Start()
    {
        rb = GetComponent<Rigidbody>();
        spawner = FindFirstObjectByType<coconutspawner>();
        ColorGrading.SetFloat("_Grayscale",0f);
        ColorGrading.SetFloat("_Sunset",0f);
        ColorGrading.SetFloat("_PixelationToggle",0f);
        IslandMat.SetFloat("_TextureToggle",1f);
        health = maxHealth;
    }

    // Update is called once per frame
    private void Update()
    {
        moveDir = new Vector2(0, 0);
        if(Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow))
        {
            moveDir.y = 1;
            CreateFootPrint();
        }else if (Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow))
        {
            moveDir.y = -1;
            CreateFootPrint();
        }
        if(Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow))
        {
            moveDir.x = 1;
            CreateFootPrint();
        }else if (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow))
        {
            moveDir.x = -1;
            CreateFootPrint();
        }
        if (Input.GetKeyDown(KeyCode.Alpha6))
        {
            if (IslandMat.GetFloat("_TextureToggle") == 0f){
                IslandMat.SetFloat("_TextureToggle",1f);
            } else
            {
                IslandMat.SetFloat("_TextureToggle",0f);
            }

        }
        vignetteAmount -= Time.deltaTime * vignetteDrainSpeed;
        if(vignetteAmount < 0) vignetteAmount = 0;
        ColorGrading.SetFloat("_Vignette",vignetteAmount);
    }
    void FixedUpdate()
    {
        rb.linearVelocity = new Vector3(moveDir.x * speed, rb.linearVelocity.y, moveDir.y * speed);
    }
    private void OnCollisionStay(Collision collision)
    {
        if (collision.transform.CompareTag("Seagull"))
        {
            health -= Time.deltaTime * 10;
            try
            {
                HP_UI[(Mathf.RoundToInt(health)/2)-1].color = Color.black;
            }
            catch
            {
                Debug.Log("Dead");
            }

            if (health <= 0)
            {
                Debug.Log("YOU DEAD!!!");
                playAgainButton.SetActive(true);
                loseText.SetActive(true);
                ColorGrading.SetFloat("_Grayscale", 1f);
                ColorGrading.SetFloat("_PixelationToggle", 1f);
            }
            vignetteAmount += Time.deltaTime * vignetteSpeed;
            if(vignetteAmount > 1) vignetteAmount = 1;
            ColorGrading.SetFloat("_Vignette", vignetteAmount);
        }
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.transform.CompareTag("Coconut"))
        {
            GameObject particles = Instantiate(PickUpParticles, transform.position , Quaternion.Euler(-90f, 0f, 0f));
            Destroy(particles,2);

            coconuts++;
            CoconutCounter.text = ""+coconuts;
            Debug.Log("Coconut collected!!");
            if(coconuts >= coconutsToWin)
            {
                Debug.Log("YOU WIN!!");
                ColorGrading.SetFloat("_Sunset",1f);
                playAgainButton.SetActive(true);
                winText.SetActive(true);
            }
            other.gameObject.SetActive(false);
            spawner.SpawnCoconut();
        }
    }
    public void CreateFootPrint()
    {
        leavefootprint++;

        if (leavefootprint > 30)
        {
            if (stepLeft)
            {
                Instantiate(leftFootPrint, transform.position - (transform.up/3), Quaternion.Euler(90f, 0f, 0f));

                stepLeft = false;

            }
            else
            {

                GameObject newFootprint = Instantiate(rightFootPrint, transform.position - (transform.up/3), Quaternion.Euler(90f, 0f, 0f));
        
                stepLeft = true;

            }
            leavefootprint = 0;
        }
    }
}
