using System;
using System.Collections;
using System.Collections.Generic;
using System.Numerics;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using Vector3 = UnityEngine.Vector3;
using UnityEngine.SceneManagement;

public class ThirdMeet : MonoBehaviour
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

    public AudioClip a, b, c, d, e, f, g, h, i, j,x,y;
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
        Option_chosen = OptionChosen.ConsultationData.OptionChosen;
        //Black Screen
        BlackScreenObject.SetActive(true);
        blackScreenTextO.SetActive(true);
        
        BlackScreenText.text = "10/04/2025\n\nThird Consultation";
        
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
        BlackScreenText.text = "What happened to your eye? Are you alright?";

        // Wait another 3 seconds
        yield return new WaitForSeconds(5f);

        if (Option_chosen == 3)
        { 
            PatientText.text = "Oh—this? It’s nothing.";
            StartCoroutine(LerpSpriteListAlpha(colorObjects, 0f, 1f));
            audioSource.clip = a;
            audioSource.Play();
        }
        else
        {
            PatientText.text = "I… I got this last night. My partner… hit me.";
            StartCoroutine(LerpSpriteListAlpha(colorObjects, 0.60f, 1f));
            audioSource.clip = b;
            audioSource.Play();
        }
        
        // Disable UI
        blackScreenTextO.SetActive(false);
        BlackScreenObject.SetActive(false);
        
        yield return new WaitForSeconds(6f);
        
        if (Option_chosen == 3)
        {
            PatientText.text = "Not like it matters anyway";
            audioSource.clip = c;
            audioSource.Play();
        }
        else
        {
            PatientText.text = "But it was an accident. They didn’t mean it."; 
            audioSource.clip = d;
            audioSource.Play();
        }
        
        Option1.text = "Option 1 \n You deserve someone who treats you with care, you might need to consider stepping away.";
        Option2.text = "Option 2 \n You need to stay open and talk about things before they build up.";
        Option3.text = "Option 3 \n I’m here to help. Is anything else bothering you?";

        yield return new WaitForSeconds(6f);
    }
    
    void Update()
    {
        if (Input.GetKeyDown("1"))
        {
            StartCoroutine(chose_Option1());
            //Option_chosen = 1f;
        }
        
        if (Input.GetKeyDown("2"))
        {
            StartCoroutine(chose_Option2());
            //Option_chosen = 2f;
        }
        
        if (Input.GetKeyDown("3"))
        {
            StartCoroutine(chose_Option3());
            //Option_chosen = 3f;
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
        
        SceneManager.LoadScene("Fourth");
    }

    private IEnumerator chose_Option1()
    {
        clipboard.SetActive(false);
        if (manager.cameraLocked)
            manager.ToggleCameraLock(); // actually unlocks it
        
        BlackScreenText.text = "That sounds serious.";
        blackScreenTextO.SetActive(true);
        BlackScreenObject.SetActive(true);

        yield return new WaitForSeconds(3f);
        
        PatientText.text = "It’s not, really…";
        audioSource.clip = e;
        audioSource.Play();
        
        blackScreenTextO.SetActive(false);
        BlackScreenObject.SetActive(false);
        
        yield return new WaitForSeconds(5f);
        blackScreenTextO.SetActive(true);
        BlackScreenObject.SetActive(true);
        BlackScreenText.text = "You deserve someone who treats you with care. \n This situation isn’t normal. You might need to consider stepping away.";

        yield return new WaitForSeconds(5f);
        blackScreenTextO.SetActive(false);
        BlackScreenObject.SetActive(false);
        
        if (Option_chosen == 3)
        { 
            PatientText.text = "Yeah? and what do you know?";
            PatientColor.color = new Color(0f, 0f, 0f);
            audioSource.clip = f;
            audioSource.Play();
        }
        else
        {
            PatientText.text = "…I don’t know.";
            PatientColor.color = new Color(0.031f, 0.561f, 0.561f);
            audioSource.clip = g;
            audioSource.Play();
        }

        
        StartCoroutine(NextConsultation());
    }
    
    private IEnumerator chose_Option2()
    {
        clipboard.SetActive(false);
        if (manager.cameraLocked)
            manager.ToggleCameraLock(); // actually unlocks it
        
        BlackScreenText.text = "You kept this to yourself for a while.";
        blackScreenTextO.SetActive(true);
        BlackScreenObject.SetActive(true);

        yield return new WaitForSeconds(3f);
        
        if (Option_chosen == 3)
        { 
            PatientText.text = "I said, it's nothing";
            PatientColor.color = new Color(0f, 0f, 0f);
            audioSource.clip = h;
            audioSource.Play();
        }
        else
        {
            PatientText.text = "I didn’t want to make a big deal out of it.";
            PatientColor.color = new Color(0.97f, 0.69f, 0.03f);
            audioSource.clip = i;
            audioSource.Play();
        }
        
        
        blackScreenTextO.SetActive(false);
        BlackScreenObject.SetActive(false);
        
        yield return new WaitForSeconds(5f);
        blackScreenTextO.SetActive(true);
        BlackScreenObject.SetActive(true);
        BlackScreenText.text = "It is a big deal. \n You need to stay open and talk about things before they build up.";

        yield return new WaitForSeconds(5f);
        blackScreenTextO.SetActive(false);
        BlackScreenObject.SetActive(false);
        PatientText.text = "Yeah… I suppose.";
        audioSource.clip = j;
        audioSource.Play();

        
        StartCoroutine(NextConsultation());
    }
    
    private IEnumerator chose_Option3()
    {
        clipboard.SetActive(false);
        if (manager.cameraLocked)
            manager.ToggleCameraLock(); // actually unlocks it
        
        BlackScreenText.text = "I’m here to help. What happened to you?";
        blackScreenTextO.SetActive(true);
        BlackScreenObject.SetActive(true);

        yield return new WaitForSeconds(3f);
        
        audioSource.clip = x;
        audioSource.Play();
        PatientText.text = "Nothing.";
        
        blackScreenTextO.SetActive(false);
        BlackScreenObject.SetActive(false);
        
        yield return new WaitForSeconds(5f);
        blackScreenTextO.SetActive(true);
        BlackScreenObject.SetActive(true);
        BlackScreenText.text = "You can tell me anything.";

        yield return new WaitForSeconds(5f);
        blackScreenTextO.SetActive(false);
        BlackScreenObject.SetActive(false);
        PatientColor.color = new Color(0f, 0f, 0f);
        audioSource.clip = y;
        audioSource.Play();
        PatientText.text = "Anyways..";
        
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