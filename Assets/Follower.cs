using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Follower : MonoBehaviour
{
    [SerializeField] private GameObject follower;
    [SerializeField] private GameObject player;
    void Start()
    {
        follower.transform.position = new Vector3(player.transform.position.x, player.transform.position.y, follower.transform.position.z);
    }
    void Update()
    {
        follower.transform.position = new Vector3(player.transform.position.x, follower.transform.position.y, follower.transform.position.z);
    }
}