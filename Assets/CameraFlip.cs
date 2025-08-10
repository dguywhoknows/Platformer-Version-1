using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
public class CameraFlip : MonoBehaviour
{
    [SerializeField] public Matrix4x4 mat;
    private void Start()
    {
        mat = Camera.main.projectionMatrix;
    }
    public void mirror()
    {
        mat *= Matrix4x4.Scale(new Vector3(-1, 1, 1));
        Camera.main.projectionMatrix = mat;
    }
}