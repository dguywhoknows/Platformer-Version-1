using Cinemachine;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Unity.VisualScripting;
using UnityEngine;
public class SquareMovement : MonoBehaviour
{
    [SerializeField] private GameObject player;
    [SerializeField] private float speed = 4f;
    [SerializeField] public Rigidbody2D rb;
    [SerializeField] public float jumpForce = 6f;
    [SerializeField] public bool colWithFloor;
    [SerializeField] public bool mirrored = false;
    [SerializeField] public bool reverseGravity = false;
    [SerializeField] public CinemachineVirtualCamera camerad;
    [SerializeField] CameraFlip cameral;
    [SerializeField] public string gameMode = "square";
    [SerializeField] private bool ballJump = false;
    [SerializeField] private SpriteRenderer sr;
    [SerializeField] private PolygonCollider2D bc;
    [SerializeField] private Sprite grav;
    [SerializeField] private Sprite cube;
    [SerializeField] private Sprite fly;
    [SerializeField] private bool padJump;
    [SerializeField] private GameObject floor;
    [SerializeField] private BoxCollider2D floorCollider;
    [SerializeField] private float currentRotation = 0f;
    [SerializeField] private GameObject pref;
    [SerializeField] public List<GameObject> clones = new List<GameObject>();
    void Start()
    {
        rb = player.GetComponent<Rigidbody2D>();
        sr = player.GetComponent<SpriteRenderer>();
        bc = player.GetComponent<PolygonCollider2D>();
        floorCollider = floor.GetComponent<BoxCollider2D>();
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.GetComponent<BoxCollider2D>().CompareTag("SmallOrb"))
        {
            ballJump = true;
            colWithFloor = true;
            jumpForce = 6f;
        }
        if (collision.GetComponent<BoxCollider2D>().CompareTag("MediumOrb"))
        {
            ballJump = true;
            colWithFloor = true;
            jumpForce = 8f;
        }
        if (collision.GetComponent<BoxCollider2D>().CompareTag("BigOrb"))
        {
            ballJump = true;
            colWithFloor = true;
            jumpForce = 10f;
        }
        if (collision.GetComponent<BoxCollider2D>().CompareTag("UpsideDown"))
        {
            reverseGravity = true;
            rb.gravityScale = -1;
        }
        if (collision.GetComponent<BoxCollider2D>().CompareTag("RightSideUp"))
        {
            reverseGravity = false;
            rb.gravityScale = 1;
        }
        if (collision.GetComponent<BoxCollider2D>().CompareTag("Mirror"))
        {
            mirrored = true;
            cameral.mirror();
        }
        if (collision.GetComponent<BoxCollider2D>().CompareTag("RightWay"))
        {
            mirrored = false;
            cameral.mirror();
        }
        if (collision.GetComponent<BoxCollider2D>().CompareTag("ToSquare"))
        {
            gameMode = "square";
        }
        if (collision.GetComponent<BoxCollider2D>().CompareTag("ToGravity"))
        {
            gameMode = "gravity";
        }
        if (collision.GetComponent<BoxCollider2D>().CompareTag("ToFly"))
        {
            currentRotation = 270f;
            gameMode = "fly";
        }
        if (collision.GetComponent<BoxCollider2D>().CompareTag("OneSpeed"))
        {
            speed = 4f;
            Vector2 velocityz = rb.velocity;
            velocityz.x = speed;
            rb.velocity = velocityz;
        }
        if (collision.GetComponent<BoxCollider2D>().CompareTag("TwoSpeed"))
        {
            speed = 6f;
            Vector2 velocityz = rb.velocity;
            velocityz.x = speed;
            rb.velocity = velocityz;
        }
        if (collision.GetComponent<BoxCollider2D>().CompareTag("ThreeSpeed"))
        {
            speed = 9f;
            Vector2 velocityz = rb.velocity;
            velocityz.x = speed;
            rb.velocity = velocityz;
        }
        if (collision.GetComponent<BoxCollider2D>().CompareTag("HalfSpeed"))
        {
            speed = 2.5f;
            Vector2 velocityz = rb.velocity;
            velocityz.x = speed;
            rb.velocity = velocityz;
        }
    }
    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.GetComponent<BoxCollider2D>().CompareTag("SmallOrb") || collision.GetComponent<BoxCollider2D>().CompareTag("MediumOrb") || collision.GetComponent<BoxCollider2D>().CompareTag("BigOrb"))
        {
            ballJump = false;
            colWithFloor = false;
        }
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (gameMode == "fly" && collision.collider.CompareTag("StandBlock"))
        {
            floorCollider = collision.collider.GetComponent<BoxCollider2D>();
            currentRotation = 270f;
            speed = 8f;
            rb.freezeRotation = true;
        }
        if (collision.collider.CompareTag("StandBlock"))
        {
            colWithFloor = true;
            jumpForce = 6f;
        }
        if (collision.collider.CompareTag("Pad"))
        {
            jumpForce = 8;
            padJump = true;
        }
        if (collision.collider.CompareTag("BigPad"))
        {
            jumpForce = 10;
            padJump = true;
        }
        if (collision.collider.CompareTag("SmallPad"))
        {
            jumpForce = 6;
            padJump = true;
        }
    }
    private void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.collider.CompareTag("StandBlock"))
        {
            colWithFloor = false;
        }
        if (gameMode == "fly" && collision.collider.CompareTag("StandBlock"))
        {
            rb.freezeRotation = false;
            speed = 6f;
        }
        if (collision.collider.CompareTag("Pad") || collision.collider.CompareTag("SmallPad") || collision.collider.CompareTag("BigPad"))
        {
            padJump = false;
        }
    }
    private IEnumerator rotate(Vector3 axis, float angle, float duration)
    {
        Quaternion centre = transform.rotation;
        centre *= Quaternion.Euler(axis * angle);
        float elapsedTime = 0.0f;
        while (elapsedTime < duration)
        {
            transform.rotation = Quaternion.Slerp(centre, centre, elapsedTime / duration);
            elapsedTime += Time.deltaTime;
            yield return null;
        }
        transform.rotation = centre;
    }
    void Update()
    {
        player.transform.rotation = Quaternion.Euler(0f, 0f, currentRotation);
        Vector2 velocitys = rb.velocity;
        velocitys.x = speed;
        rb.velocity = velocitys;
        if (rb.gravityScale > 0)
        {
            reverseGravity = false;
        }
        if (rb.gravityScale < 0)
        {
            reverseGravity = true;
        }
        if (gameMode == "square") {
            currentRotation = 0f;
            speed = 4f;
            sr.sprite = cube;
            rb.freezeRotation = true;
            bc.points[0] = new Vector2(-0.5f, 0.5f);
            bc.points[1] = new Vector2(0.5f, 0.5f);
            bc.points[2] = new Vector2(0.5f, -0.5f);
            bc.points[3] = new Vector2(-0.5f, -0.5f);
            bc.points[4] = new Vector2(-0.5f, -0.5f);
            bc.points[5] = new Vector2(-0.5f, -0.5f);
            floorCollider.size = new Vector2(1f, 1f);
            floorCollider.offset = new Vector2(0f, 0f);
            if (!reverseGravity)
            {
                rb.gravityScale = 1;
            }
            else
            {
                rb.gravityScale = -1;
            }
        }
        if (gameMode == "gravity")
        {
            currentRotation = 0f;
            speed = 4f;
            sr.sprite = grav;
            rb.freezeRotation = true;
            bc.points[0] = new Vector2(-0.26f, 0.44f);
            bc.points[1] = new Vector2(0.26f, 0.44f);
            bc.points[2] = new Vector2(0.5f, 0f);
            bc.points[3] = new Vector2(0.26f, -0.44f);
            bc.points[4] = new Vector2(-0.26f, -0.44f);
            bc.points[5] = new Vector2(-0.5f, 0f);
            floorCollider.size = new Vector2(1f, 1f);
            floorCollider.offset = new Vector2(0f, 0f);
            if (Input.GetMouseButton(0) && colWithFloor && !ballJump)
            {
                if (!reverseGravity)
                {
                    rb.gravityScale = -1;
                    reverseGravity = true;
                }
                else
                {
                    rb.gravityScale = 1;
                    reverseGravity = false;
                }
            }
        }
        if (gameMode == "fly")
        {
            rb.gravityScale = 0;
            speed = 6f;
            bc.points[0] = new Vector2(0f, 0.23f);
            bc.points[1] = new Vector2(0.32f, -0.18f);
            bc.points[2] = new Vector2(0.16f, -0.18f);
            bc.points[3] = new Vector2(0f, 0f);
            bc.points[4] = new Vector2(-0.16f, -0.18f);
            bc.points[5] = new Vector2(-0.32f, -0.18f);
            floorCollider.size = new Vector2(1f, 1f);
            floorCollider.offset = new Vector2(0f, 0f);
            sr.sprite = fly;
            if (reverseGravity) {
                if (Input.GetMouseButton(0))
                {
                    velocitys.y = -jumpForce;
                    StartCoroutine(rotate(Vector3.back, 45f, 0f));
                    clones.Add(Instantiate(pref, new Vector3(transform.position.x - 0.65f, transform.position.y, transform.position.z), transform.rotation));
                }
                else
                {
                    if (!colWithFloor)
                    {
                        velocitys.y = jumpForce;
                        StartCoroutine(rotate(Vector3.forward, 405f, 0f));
                        clones.Add(Instantiate(pref, new Vector3(transform.position.x, transform.position.y - 0.65f, transform.position.z), transform.rotation));
                    }
                }
            }
            else
            {
                if (Input.GetMouseButton(0))
                {
                    velocitys.y = jumpForce;
                    StartCoroutine(rotate(Vector3.forward, 405f, 0f));
                    clones.Add(Instantiate(pref, new Vector3(transform.position.x, transform.position.y - 0.65f, transform.position.z), transform.rotation));
                }
                else
                {
                    if (!colWithFloor)
                    {
                        velocitys.y = -jumpForce;
                        StartCoroutine(rotate(Vector3.back, 45f, 0f));
                        clones.Add(Instantiate(pref, new Vector3(transform.position.x - 0.65f, transform.position.y, transform.position.z), transform.rotation));
                    }
                }
            }
            if(colWithFloor)
            {
                currentRotation = 270f;
                clones.Add(Instantiate(pref, new Vector3(transform.position.x - 0.5f, transform.position.y - 0.425f, transform.position.z), transform.rotation));
            }
            rb.velocity = velocitys;
        }
        if (Input.GetMouseButton(0) && !ballJump || (Input.GetMouseButtonDown(0) || padJump))
        {
            if (colWithFloor)
            {
                if (gameMode == "square" || gameMode == "gravity" && ballJump == true || padJump == true)
                {
                    if (reverseGravity)
                    {
                        velocitys.y = -jumpForce;
                    }
                    else
                    {
                        velocitys.y = jumpForce;
                    }
                }
                if (gameMode == "gravity" && ballJump == false && padJump == false)
                {
                    reverseGravity = !reverseGravity;
                }
                rb.velocity = velocitys;
            }
        }
        for(int i = 0; i < clones.Count; i++)
        {
            if (clones[i].transform.position.x <= transform.position.x - 3f || clones[i].transform.position.x >= transform.position.x + 3f)
            {
                Destroy(clones[i]);
                clones.RemoveAt(i);
            }
        }
    }
}