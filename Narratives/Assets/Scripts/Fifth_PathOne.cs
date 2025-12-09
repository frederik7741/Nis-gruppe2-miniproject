using System;
using System.Collections;
using System.Collections.Generic;
using System.Numerics;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using Vector3 = UnityEngine.Vector3;
using UnityEngine.SceneManagement;

public class Fifth_PathOne : MonoBehaviour
{
    public Manager manager;
    //Sort skærm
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

    public AudioClip a, b, c, d,aa,bb,cc,dd;
    public AudioClip Audio_doorclosing;

    //Branching
    public float Option_chosen;
    public SecondMeet SecondMeet;
    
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
        PatientColor.color = new Color(1f, 1f, 1f);
        
        Option_chosen = OptionChosen.ConsultationData.OptionChosen;
        //Black Screen
        BlackScreenObject.SetActive(true);
        blackScreenTextO.SetActive(true);
        
        BlackScreenText.text = "24/04/2025\n\nFifth Consultation";
        
        //Audio
        audioSource.clip = Audio_doorclosing;
        audioSource.Play();

        if (Option_chosen == 1)
        {
            StartCoroutine(SequenceA());
        }
        else
        {
            StartCoroutine(SequenceB());
        }

    }

    private IEnumerator SequenceA()
    {
        // Wait 3 seconds
        yield return new WaitForSeconds(5f);
        
        PatientText.text = "Hey… thanks for seeing me.";
        audioSource.clip = a;
        audioSource.Play();
        blackScreenTextO.SetActive(false);
        BlackScreenObject.SetActive(false);

        // Wait another 3 seconds
        yield return new WaitForSeconds(5f);
        BlackScreenText.text = "Of course, how have things been? \n I missed you last week.";
        blackScreenTextO.SetActive(true);
        BlackScreenObject.SetActive(true);

        yield return new WaitForSeconds(5f);
        PatientText.text = "I, uh… I ended things. We broke up.";
        audioSource.clip = b;
        audioSource.Play();
        StartCoroutine(LerpSpriteListAlpha(colorObjects, 1f, 2f));
        PatientColor.color = new Color(0.2f, 0.6f, 1f);
        blackScreenTextO.SetActive(false);
        BlackScreenObject.SetActive(false);

        yield return new WaitForSeconds(3f);
        PatientText.text = "“It was hard, but it was the right choice.";
        audioSource.clip = c;
        audioSource.Play();
        
        
        yield return new WaitForSeconds(3f);
        blackScreenTextO.SetActive(true);
        BlackScreenObject.SetActive(true);
        BlackScreenText.text = "I am sorry to hear that, \n but I feel like it was for the better as well, \n you made the right decision.";
        
        yield return new WaitForSeconds(3f);
        blackScreenTextO.SetActive(false);
        BlackScreenObject.SetActive(false);
        PatientText.text = "Yeah. I think I’ll be okay. \n I don’t need therapy anymore… \n but thank you for helping.";
        audioSource.clip = d;
        audioSource.Play();
        
        yield return new WaitForSeconds(3f);
        blackScreenTextO.SetActive(true);
        BlackScreenObject.SetActive(true);
        BlackScreenText.text = "No worries, \n feel free to call me if anything else comes up. Best of luck.";

        
        Option1.text = "Option 1";
        Option2.text = "Option 2";
        Option3.text = "Option 3";

        yield return new WaitForSeconds(5f);
        blackScreenTextO.SetActive(false);
        BlackScreenObject.SetActive(false);
    }
    
    private IEnumerator SequenceB()
    {
        // Wait 3 seconds
        yield return new WaitForSeconds(5f);
        
        PatientText.text = "Hi. \n Sorry for missing the last appointment.";
        audioSource.clip = aa;
        audioSource.Play();
        blackScreenTextO.SetActive(false);
        BlackScreenObject.SetActive(false);

        // Wait another 3 seconds
        yield return new WaitForSeconds(5f);
        BlackScreenText.text = "No worries, how have things been?";
        blackScreenTextO.SetActive(true);
        BlackScreenObject.SetActive(true);

        yield return new WaitForSeconds(5f);
        PatientText.text = "Better, actually. \n We talked everything through.";
        audioSource.clip = bb;
        audioSource.Play();
        blackScreenTextO.SetActive(false);
        BlackScreenObject.SetActive(false);
        
        yield return new WaitForSeconds(3f);
        PatientColor.color = new Color(0.68f, 1f, 0.4f);
        StartCoroutine(LerpSpriteListAlpha(colorObjects, 1f, 2f));
        blackScreenTextO.SetActive(false);
        BlackScreenObject.SetActive(false);
        PatientText.text = "We started couple counseling together.";
        audioSource.clip = cc;
        audioSource.Play();
        
        yield return new WaitForSeconds(3f);
        blackScreenTextO.SetActive(true);
        BlackScreenObject.SetActive(true);
        BlackScreenText.text = "I’m glad to hear you’re getting support.";
        
        yield return new WaitForSeconds(3f);
        blackScreenTextO.SetActive(false);
        BlackScreenObject.SetActive(false);
        PatientText.text = "Yeah. I think we’re on the right track.\n However we still have some way to go..";
        audioSource.clip = dd;
        audioSource.Play();

        yield return new WaitForSeconds(7f);
        blackScreenTextO.SetActive(true);
        BlackScreenObject.SetActive(true);
        BlackScreenText.text = "Well, I am glad to hear you’re trying to fix things.";
        
        yield return new WaitForSeconds(3f);
        BlackScreenText.text = "if you ever need help again, feel free to contact me anytime, best of luck";
        
        Option1.text = "Option 1";
        Option2.text = "Option 2";
        Option3.text = "Option 3";

        yield return new WaitForSeconds(5f);
        blackScreenTextO.SetActive(false);
        BlackScreenObject.SetActive(false);
    }
    
    private IEnumerator NextConsultation()
    {
        yield return new WaitForSeconds(4f);
        
        BlackScreenText.text = "";
        blackScreenTextO.SetActive(true);
        BlackScreenObject.SetActive(true);
        
        audioSource.clip = Audio_doorclosing;
        audioSource.Play();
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