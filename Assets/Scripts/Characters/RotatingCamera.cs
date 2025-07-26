using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RotatingCamera : MonoBehaviour
{
    public float rotateTime = 0.2f;

    private Transform player;

    private bool isRotating = false;

    private void Start()
    {
        player = GameObject.FindGameObjectWithTag("Player").transform;
    }

    private void Update()
    {
        Rotate();
    }

    void Rotate()
    {
        if(Input.GetKeyDown(KeyCode.Q)&&!isRotating)
        {
            StartCoroutine(RotateAround(45, rotateTime));
        }
        if (Input.GetKeyDown(KeyCode.E) && !isRotating)
        {
            StartCoroutine(RotateAround(-45, rotateTime));
        }
    }

    IEnumerator RotateAround(float angle, float time)
    {
        isRotating = true;
        float elapsedTime = 0f;
        Vector3 startPos = transform.position;
        Quaternion startRot = transform.rotation;

        transform.RotateAround(player.position, Vector3.up, angle);
        Vector3 endPos = transform.position;
        Quaternion endRot = transform.rotation;
        transform.position = startPos;
        transform.rotation = startRot;

        while (elapsedTime < time)
        {
            float t = elapsedTime / time;
            transform.RotateAround(player.position, Vector3.up, angle * Time.deltaTime / time);
            elapsedTime += Time.deltaTime;
            yield return null;
        }

        transform.position = endPos;
        transform.rotation = endRot;

        isRotating = false;
    }
}
