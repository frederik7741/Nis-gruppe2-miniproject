using System;
using System.Collections;
using System.Collections.Generic;
using System.Numerics;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using Vector3 = UnityEngine.Vector3;
using UnityEngine.SceneManagement;

public class SecondMeet : MonoBehaviour
{
    public Manager manager;
    //Sort skærm
    public int rightClicked = 0;
    public TextMeshProUGUI BlackScreenText;
    public GameObject blackScreenTextO;
    public GameObject BlackScreenObject;
    
    //Patient tekst
    public TextMeshProUGUI PatientText;
    public SpriteRenderer PatientColor;
    
    //Valgmuligheder
    public TextMeshProUGUI Option1;
    public TextMeshProUGUI Option2;
    public TextMeshProUGUI Option3;
    
    //Clipboard
    public GameObject clipboard;
    
    //Sound Effects
    public AudioSource audioSource;
    
    public AudioClip a, b, c, d, e,f,g,h;
    public AudioClip Audio_doorclosing;

    //Branching
    public float Option_chosen = 0f; 
    
    //Colors
    public List<SpriteRenderer> colorObjects;
    void Start()
    {
        foreach (var sr in colorObjects)
        {
            if (sr != null)
            {
                Color c = sr.color;
                c.a = 0f;
                sr.color = c;
            }
        }
        
        //Black Screen
        BlackScreenObject.SetActive(true);
        blackScreenTextO.SetActive(true);
        
        BlackScreenText.text = "03/04/2025\n\nSecond Consultation";
        
        //Audio
        audioSource.clip = Audio_doorclosing;
        audioSource.Play();

        StartCoroutine(Sequence());
    }

    private IEnumerator Sequence()
    {
        // Wait 3 seconds
        yield return new WaitForSeconds(5f);

        // Change texts
        BlackScreenText.text = "Good to see you again, how are you?";

        // Wait another 3 seconds
        yield return new WaitForSeconds(5f);
        
        PatientText.text = "I’m actually feeling great today.";
        audioSource.clip = a;
        audioSource.Play();

        // Disable UI
        blackScreenTextO.SetActive(false);
        BlackScreenObject.SetActive(false);
        
        yield return new WaitForSeconds(3f);
        blackScreenTextO.SetActive(true);
        BlackScreenObject.SetActive(true);
        BlackScreenText.text = "That’s great to hear. \n How has been it been since the last consultation";
        
        yield return new WaitForSeconds(3f);
        blackScreenTextO.SetActive(false);
        BlackScreenObject.SetActive(false);
        PatientText.text = "Last time? Oh, that was just a passing thing. \n Really. Every couple fights once in a while.";
        audioSource.clip = b;
        audioSource.Play();
        
        Option1.text = "Option 1 \n It’s okay to feel down sometimes. \n What matters is being honest with how you feel.";
        Option2.text = "Option 2 \n I think we need to talk about what happened. \n What would you do next time things escalate?";
        Option3.text = "Option 3 \n I won’t push it any further then.";

        yield return new WaitForSeconds(6f);
    }
    
    void Update()
    {
        if (Input.GetKeyDown("1"))
        {
            StartCoroutine(chose_Option1());
            OptionChosen.ConsultationData.OptionChosen = 1f;
        }
        
        if (Input.GetKeyDown("2"))
        {
            StartCoroutine(chose_Option2());
            OptionChosen.ConsultationData.OptionChosen = 2f;
        }
        
        if (Input.GetKeyDown("3"))
        {
            StartCoroutine(chose_Option3());
            OptionChosen.ConsultationData.OptionChosen = 3f;
        }
    }

    private IEnumerator NextConsultation()
    {
        yield return new WaitForSeconds(4f);
        
        BlackScreenText.text = "Let’s check back in next week then.";
        blackScreenTextO.SetActive(true);
        BlackScreenObject.SetActive(true);
        
        audioSource.clip = Audio_doorclosing;
        audioSource.Play();
        
        yield return new WaitForSeconds(4f);
        
        SceneManager.LoadScene("Third");
    }

    private IEnumerator chose_Option1()
    {
        clipboard.SetActive(false);
        if (manager.cameraLocked)
            manager.ToggleCameraLock(); // actually unlocks it
        
        BlackScreenText.text = "You seem upbeat today. How are things?";
        blackScreenTextO.SetActive(true);
        BlackScreenObject.SetActive(true);

        yield return new WaitForSeconds(3f);
        
        PatientText.text = "I’m fine. Really.";
        audioSource.clip = c;
        audioSource.Play();
        
        blackScreenTextO.SetActive(false);
        BlackScreenObject.SetActive(false);
        
        yield return new WaitForSeconds(5f);
        blackScreenTextO.SetActive(true);
        BlackScreenObject.SetActive(true);
        BlackScreenText.text = "It’s okay to feel down sometimes. \n What matters is believing in yourself and being honest with how you feel.";

        yield return new WaitForSeconds(5f);
        StartCoroutine(LerpSpriteListAlpha(colorObjects, 0.4f, 1f));
        blackScreenTextO.SetActive(false);
        BlackScreenObject.SetActive(false);
        PatientColor.color = new Color(0.031f, 0.561f, 0.561f);
        PatientText.text = "…Maybe.";
        audioSource.clip = d;
        audioSource.Play();
        
        StartCoroutine(NextConsultation());
    }
    
    private IEnumerator chose_Option2()
    {
        clipboard.SetActive(false);
        if (manager.cameraLocked)
            manager.ToggleCameraLock(); // actually unlocks it
        
        BlackScreenText.text = "I can see something is still bothering you.";
        blackScreenTextO.SetActive(true);
        BlackScreenObject.SetActive(true);

        yield return new WaitForSeconds(3f);
        
        PatientText.text = "No, no. I said everything is fine.";
        audioSource.clip = e;
        audioSource.Play();
        
        blackScreenTextO.SetActive(false);
        BlackScreenObject.SetActive(false);
        
        yield return new WaitForSeconds(5f);
        blackScreenTextO.SetActive(true);
        BlackScreenObject.SetActive(true);
        BlackScreenText.text = "I think we need to talk about what happened.\n What would you do next time things escalate?";

        yield return new WaitForSeconds(5f);
        StartCoroutine(LerpSpriteListAlpha(colorObjects, 0.4f, 1f));
        blackScreenTextO.SetActive(false);
        BlackScreenObject.SetActive(false);
        PatientColor.color = new Color(0.97f, 0.69f, 0.03f);
        PatientText.text = "…I don’t know.";
        audioSource.clip = f;
        audioSource.Play();
        
        StartCoroutine(NextConsultation());
    }
    
    private IEnumerator chose_Option3()
    {
        clipboard.SetActive(false);
        if (manager.cameraLocked)
            manager.ToggleCameraLock(); // actually unlocks it
        
        BlackScreenText.text = "Well if everything fine..";
        blackScreenTextO.SetActive(true);
        BlackScreenObject.SetActive(true);

        yield return new WaitForSeconds(3f);
        
        PatientText.text = "Yeah, everything’s good.";
        audioSource.clip = g;
        audioSource.Play();
        
        blackScreenTextO.SetActive(false);
        BlackScreenObject.SetActive(false);
        
        yield return new WaitForSeconds(5f);
        blackScreenTextO.SetActive(true);
        BlackScreenObject.SetActive(true);
        BlackScreenText.text = "I won’t push it any further then.";

        yield return new WaitForSeconds(5f);
        StartCoroutine(LerpSpriteListAlpha(colorObjects, 0f, 1f));
        blackScreenTextO.SetActive(false);
        BlackScreenObject.SetActive(false);
        PatientColor.color = new Color(0f, 0f, 0f);
        PatientText.text = "Thanks";
        audioSource.clip = h;
        audioSource.Play();
        
        StartCoroutine(NextConsultation());
    }
    
    IEnumerator LerpSpriteListAlpha(List<SpriteRenderer> sprites, float targetAlpha, float duration)
    {
        // Set starting alpha to 0
        foreach (var sr in sprites)
        {
            if (sr != null)
            {
                var c = sr.color;
                c.a = 0f;
                sr.color = c;
            }
        }

        float t = 0f;

        while (t < duration)
        {
            float lerp = t / duration;

            foreach (var sr in sprites)
            {
                if (sr != null)
                {
                    var c = sr.color;
                    c.a = Mathf.Lerp(0f, targetAlpha, lerp);
                    sr.color = c;
                }
            }

            t += Time.deltaTime;
            yield return null;
        }

        // Snap to exact final alpha
        foreach (var sr in sprites)
        {
            if (sr != null)
            {
                var c = sr.color;
                c.a = targetAlpha;
                sr.color = c;
            }
        }
    }
}