using System.Collections;
using System.Collections.Generic;
using UnityEngine;
public class Spike : MonoBehaviour
{
    [SerializeField] private GameObject RespawnPoint;
    [SerializeField] private GameObject player;
    [SerializeField] public SquareMovement sq;
    [SerializeField] public CameraFlip cameral;
    private void Start()
    {
        sq = player.GetComponent<SquareMovement>();
    }
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.otherCollider.CompareTag("Spike"))
        {
            RespawnPlayer();
        }
    }
    public void RespawnPlayer()
    {
        player.transform.position = RespawnPoint.transform.position;
        sq.reverseGravity = false;
        sq.rb.gravityScale = 1;
        if(sq.mirrored)
        {
            cameral.mirror();
        }
        sq.mirrored = false;
        sq.gameMode = "square";
    }
}