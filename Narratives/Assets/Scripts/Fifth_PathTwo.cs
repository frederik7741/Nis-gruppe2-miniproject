using System;
using System.Collections;
using System.Collections.Generic;
using System.Numerics;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using Vector3 = UnityEngine.Vector3;
using UnityEngine.SceneManagement;

public class SecondFifthMeet : MonoBehaviour
{
    public Manager manager;
    //Sort skærm
    public TextMeshProUGUI BlackScreenText;
    public GameObject blackScreenTextO;
    public GameObject BlackScreenObject;
    
    
    //Newspaper
    public GameObject newspaperstack; 
    public SpriteRenderer newspaperstackSprite;
    public bool newspaperTime = false;

    public GameObject missing_poster;
    
    //Patient tekst
    public TextMeshProUGUI PatientText;
    
    //Valgmuligheder
    public TextMeshProUGUI Option1;
    public TextMeshProUGUI Option2;
    public TextMeshProUGUI Option3;
    
    
    //Sound Effects
    public AudioSource audioSource;
    
    public AudioClip Audio_doorclosing;
    public AudioClip a,b;

    //Branching
    public float Option_chosen;
    
    //Colors
    public List<SpriteRenderer> colorObjects;
    void Start()
    {
        foreach (var sr in colorObjects)
        {
            if (sr != null)
            {
                Color c = sr.color;
                c.a = 1f;
                sr.color = c;
            }
        }
        
        Option_chosen = OptionChosen.ConsultationData.OptionChosen;
        //Black Screen
        BlackScreenObject.SetActive(true);
        blackScreenTextO.SetActive(true);
        
        BlackScreenText.text = "24/04/2025\n\nFifth Consultation";
        
        //Audio
        audioSource.clip = Audio_doorclosing;
        audioSource.Play();
        
        StartCoroutine(Sequence());
    }

    private void Update()
    {
        if (Input.GetMouseButton(1))
        {
            newspaperTime = true;
            missing_poster.SetActive(true);

            StartCoroutine(NextConsultation());
        }
    }

    private IEnumerator Sequence()
    {
        yield return new WaitForSeconds(5f);
        PatientText.text = "He's not here today either..";
        audioSource.clip = a;
        audioSource.Play();
        StartCoroutine(LerpSpriteListAlpha(colorObjects, 0f, 3f));
        blackScreenTextO.SetActive(false);
        BlackScreenObject.SetActive(false);
        
        yield return new WaitForSeconds(3f);
        blackScreenTextO.SetActive(true);
        BlackScreenObject.SetActive(true);
        BlackScreenText.text = "Hmm, weird, \n let me know if he calls.";
        
        yield return new WaitForSeconds(3f);
        blackScreenTextO.SetActive(false);
        BlackScreenObject.SetActive(false);
        PatientText.text = "Will do";
        audioSource.clip = b;
        audioSource.Play();
        
        yield return new WaitForSeconds(3f);
        blackScreenTextO.SetActive(true);
        BlackScreenObject.SetActive(true);
        BlackScreenText.text = "Thank you.";
        
        Option1.text = "Option 1";
        Option2.text = "Option 2";
        Option3.text = "Option 3";

        yield return new WaitForSeconds(3f);
        blackScreenTextO.SetActive(false);
        BlackScreenObject.SetActive(false);

        StartCoroutine(NewspaperFocus());
    }
    
    private IEnumerator NextConsultation()
    {
        yield return new WaitForSeconds(6f);
        missing_poster.SetActive(false);
        
        BlackScreenText.text = "";
        blackScreenTextO.SetActive(true);
        BlackScreenObject.SetActive(true);
    }

    private IEnumerator NewspaperFocus()
    {
        float blinkDuration = 1f; // time to go from white to off-white
        while (!newspaperTime)
        {
            // Lerp to off-white
            yield return StartCoroutine(LerpColor(newspaperstackSprite, Color.white, new Color(1f, 0.81f, 0.7f), blinkDuration));
            // Lerp back to white
            yield return StartCoroutine(LerpColor(newspaperstackSprite, new Color(1f, 1f, 1f), Color.white, blinkDuration));
        }

        // Ensure it stays white at the end
        newspaperstackSprite.color = Color.white;
    }

    private IEnumerator LerpColor(SpriteRenderer sprite, Color start, Color end, float duration)
    {
        float time = 0f;
        while (time < duration)
        {
            sprite.color = Color.Lerp(start, end, time / duration);
            time += Time.deltaTime;
            yield return null;
        }
        sprite.color = end; // ensure it reaches the target color
    }
    
    IEnumerator LerpSpriteListAlpha(List<SpriteRenderer> sprites, float targetAlpha, float duration)
    {
        // Set starting alpha to 0
        foreach (var sr in sprites)
        {
            if (sr != null)
            {
                var c = sr.color;
                c.a = 0.6f;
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
                    c.a = Mathf.Lerp(0.6f, targetAlpha, lerp);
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