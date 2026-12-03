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

    void Start()
    {
        
    }

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            int index = Random.Range(0, answers.Length);

            answersText.text = answers[index];
        }
    }
}
