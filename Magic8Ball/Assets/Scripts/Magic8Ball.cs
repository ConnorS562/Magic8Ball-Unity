using System.Collections;
using System.Threading;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;

public class Magic8Ball : MonoBehaviour
{
    private string[] answers = { 
        "Yes", 
        "No", 
        "Maybe?", 
        "Most certainly", 
        "Not a chance",
        "Absolutly",
        "Try again",
        "Not in a million years",
        "Could've yesterday",
        "Why are you asking me?"
    };

    public TextMeshProUGUI answersText;
    public Transform magic8Ball;
    public float animationDuration = 1f;

    private bool readyToShake = true;


    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space) && readyToShake)
        {
            StartCoroutine(ShakeBall());
        }
    }

    IEnumerator ShakeBall() // Function that shakes the magic8Ball left and right
    {
        readyToShake = false;

        Vector3 originalPosition = magic8Ball.position;
        int direction = 1;
        float timer = 0f;

        while (timer < animationDuration)
        {
            magic8Ball.position += new Vector3(direction, 0, 0);

            if (magic8Ball.position.x > originalPosition.x + 2 || magic8Ball.position.x < originalPosition.x - 2)
            {
                direction *= -1;
            }

            timer += Time.deltaTime;

            yield return null;
        }

        // Reset the magic8Ball's position / set it ready to shake / change the answer text
        magic8Ball.position = originalPosition;
        readyToShake = true;
        SetAnswerText();
    }

    void SetAnswerText() // Function that changes the answer text of the magic8Ball
    {
        int index = Random.Range(0, answers.Length);

        answersText.text = answers[index];
    }
}
