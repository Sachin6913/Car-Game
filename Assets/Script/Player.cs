using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class Player : MonoBehaviour
{
    public Rigidbody ball;
    public float ballforce;
    public Text score;
    public float rotationSpeed;
    public int scenename;
    public int nextscene;

    void Update()
    {
        score.text = ball.position.z.ToString("0");

        if (Input.GetKey("w"))
            ball.AddForce(0f, 0f, ballforce);

        if (Input.GetKey("s"))
            ball.AddForce(0f, 0f, -ballforce);

        if (Input.GetKey("a"))
            ball.AddForce(-ballforce, 0f, 0f);

        if (Input.GetKey("d"))
            ball.AddForce(ballforce, 0f, 0f);

        if (Input.GetKey(KeyCode.LeftArrow))
            transform.Rotate(0f, -rotationSpeed * Time.deltaTime, 0f);

        if (Input.GetKey(KeyCode.RightArrow))
            transform.Rotate(0f, rotationSpeed * Time.deltaTime, 0f);
        if (ball.position.y < -5)
        {
            SceneManager.LoadScene(scenename);
        }

        if (ball.position.z > 300)
        {
            SceneManager.LoadScene(nextscene);
        }
        

    }
}
