using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class FirstMeet : MonoBehaviour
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

    public GameObject mouseIcon;
    
    //Valgmuligheder
    public TextMeshProUGUI Option1;
    public TextMeshProUGUI Option2;
    public TextMeshProUGUI Option3;
    
    //Clipboard
    public GameObject clipboard;
    
    //Sound Effects
    public AudioSource audioSource;

    public AudioClip a, b, c, d, e;
    public AudioClip Audio_doorclosing;

    public GameObject keyGuide;
    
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
        
        BlackScreenText.text = "27/03/2025\n\nFirst Consultation";
        
        //Audio
        audioSource.clip = Audio_doorclosing;
        audioSource.Play();

        StartCoroutine(Sequence());
    }

    private IEnumerator Sequence()
    {
        
        PatientText.text = "Well… there’s been a lot of fighting with my partner.";
        
        // Wait 3 seconds
        yield return new WaitForSeconds(8f);

        // Change texts
        BlackScreenText.text = "Welcome. \n Take a seat. \n What seems to be the problem today?";

        // Wait another 3 seconds
        yield return new WaitForSeconds(8f);

        // Disable UI
        blackScreenTextO.SetActive(false);
        BlackScreenObject.SetActive(false);
        
        audioSource.clip = a;
        audioSource.Play();
        
        Option1.text = "Option 1 \n It’s okay to feel this way. We’ll sort through it together.";
        Option2.text = "Option 2 \n Honestly, I argued with my partner over who hid the TV remote last night. Ridiculous, right?";
        Option3.text = "Option 3 \n Couples fight. It happens. Maybe you’re reading too much into it.";

        yield return new WaitForSeconds(8f);
        
        BlackScreenText.text = "Right Click to respond";
        blackScreenTextO.SetActive(true);
        BlackScreenObject.SetActive(true);
        mouseIcon.SetActive(true);
        
        yield return new WaitForSeconds(5f);
        mouseIcon.SetActive(false);
        blackScreenTextO.SetActive(false);
        BlackScreenObject.SetActive(false);
    }
    
    private IEnumerator HideKeyGuideAfterDelay()
    {
        yield return new WaitForSeconds(5f);
        keyGuide.SetActive(false);
    }

    
    void Update()
    {
        if (Input.GetMouseButtonDown(1) && rightClicked == 0)
        {
            keyGuide.SetActive(true);
            StartCoroutine(HideKeyGuideAfterDelay());
            
            rightClicked = 1;
        }
        
        if (Input.GetKeyDown("1"))
        {
            StartCoroutine(chose_Option1());
        }
        
        if (Input.GetKeyDown("2"))
        {
            StartCoroutine(chose_Option2());
        }
        
        if (Input.GetKeyDown("3"))
        {
            StartCoroutine(chose_Option3());
        }
    }

    private IEnumerator NextConsultation()
    {
        yield return new WaitForSeconds(8f);
        
        BlackScreenText.text = "Let’s schedule another session and follow up.";
        blackScreenTextO.SetActive(true);
        BlackScreenObject.SetActive(true);
        
        audioSource.clip = Audio_doorclosing;
        audioSource.Play();
        
        yield return new WaitForSeconds(4f);
        
        SceneManager.LoadScene("Second");
    }

    private IEnumerator chose_Option1()
    {
        clipboard.SetActive(false);
        if (manager.cameraLocked)
            manager.ToggleCameraLock(); // actually unlocks it
        
        BlackScreenText.text = "That sounds really tough.";
        blackScreenTextO.SetActive(true);
        BlackScreenObject.SetActive(true);

        yield return new WaitForSeconds(3f);
        
        PatientText.text = "Yeah… it’s been a lot.";
        audioSource.clip = b;
        audioSource.Play();
        
        blackScreenTextO.SetActive(false);
        BlackScreenObject.SetActive(false);
        
        yield return new WaitForSeconds(5f);
        blackScreenTextO.SetActive(true);
        BlackScreenObject.SetActive(true);
        BlackScreenText.text = "It’s okay to feel this way. \n We’ll sort through it together.";

        yield return new WaitForSeconds(5f);
        StartCoroutine(LerpSpriteListAlpha(colorObjects, 0.2f, 1f));
        blackScreenTextO.SetActive(false);
        BlackScreenObject.SetActive(false);
        PatientColor.color = new Color(0.031f, 0.561f, 0.561f);
        PatientText.text = "";
        
        StartCoroutine(NextConsultation());
    }
    
    private IEnumerator chose_Option2()
    {
        clipboard.SetActive(false);
        if (manager.cameraLocked)
            manager.ToggleCameraLock(); // actually unlocks it
        
        BlackScreenText.text = "That’s stressful.";
        blackScreenTextO.SetActive(true);
        BlackScreenObject.SetActive(true);

        yield return new WaitForSeconds(3f);
        
        PatientText.text = "It really is…";
        audioSource.clip = c;
        audioSource.Play();
        
        blackScreenTextO.SetActive(false);
        BlackScreenObject.SetActive(false);
        
        yield return new WaitForSeconds(5f);
        blackScreenTextO.SetActive(true);
        BlackScreenObject.SetActive(true);
        BlackScreenText.text = "Honestly, I argued with my partner over who hid the TV remote last night. Ridiculous, right?";

        yield return new WaitForSeconds(5f);
        StartCoroutine(LerpSpriteListAlpha(colorObjects, 0.2f, 1f));
        blackScreenTextO.SetActive(false);
        BlackScreenObject.SetActive(false);
        PatientColor.color = new Color(0.97f, 0.69f, 0.03f);
        PatientText.text = "…Heh. Yeah, kind of.";
        audioSource.clip = d;
        audioSource.Play();
        
        
        StartCoroutine(NextConsultation());
    }
    
    private IEnumerator chose_Option3()
    {
        clipboard.SetActive(false);
        if (manager.cameraLocked)
            manager.ToggleCameraLock(); // actually unlocks it
        
        BlackScreenText.text = "Hmm.";
        blackScreenTextO.SetActive(true);
        BlackScreenObject.SetActive(true);

        yield return new WaitForSeconds(3f);
        
        PatientText.text = "…Is something wrong?";
        audioSource.clip = e;
        audioSource.Play();
        
        blackScreenTextO.SetActive(false);
        BlackScreenObject.SetActive(false);
        
        yield return new WaitForSeconds(5f);
        blackScreenTextO.SetActive(true);
        BlackScreenObject.SetActive(true);
        BlackScreenText.text = "Couples fight. It happens. Maybe you’re reading too much into it.";

        yield return new WaitForSeconds(5f);
        StartCoroutine(LerpSpriteListAlpha(colorObjects, 0f, 1f));
        blackScreenTextO.SetActive(false);
        BlackScreenObject.SetActive(false);
        PatientColor.color = new Color(102/255f, 0f, 102/255f);
        PatientText.text = "";
        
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