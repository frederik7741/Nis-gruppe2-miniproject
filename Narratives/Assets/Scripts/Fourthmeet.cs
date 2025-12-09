using System;
using System.Collections;
using System.Collections.Generic;
using System.Numerics;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using Vector3 = UnityEngine.Vector3;
using UnityEngine.SceneManagement;

public class FourthMeet : MonoBehaviour
{
    public Manager manager;
    //Sort skærm
    public TextMeshProUGUI BlackScreenText;
    public GameObject blackScreenTextO;
    public GameObject BlackScreenObject;
    
    //Patient tekst
    public TextMeshProUGUI PatientText;
    
    public TextMeshProUGUI Option1;
    public TextMeshProUGUI Option2;
    public TextMeshProUGUI Option3;
 
    
    //Sound Effects
    public AudioSource audioSource;

    public AudioClip a, b, c, d;
    public AudioClip Audio_doorclosing;
    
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
                c.a = 0.6f;
                sr.color = c;
            }
        }
        Option_chosen = OptionChosen.ConsultationData.OptionChosen;

        //Black Screen
        BlackScreenObject.SetActive(true);
        blackScreenTextO.SetActive(true);
        
        BlackScreenText.text = "17/04/2025\n\nFourth Consultation";
        
        //Audio
        audioSource.clip = Audio_doorclosing;
        audioSource.Play();

        StartCoroutine(Sequence());
    }

    private IEnumerator Sequence()
    {
        blackScreenTextO.SetActive(false);
        BlackScreenObject.SetActive(false);
        PatientText.text = "Excuse me—just letting you know…";
        audioSource.clip = a;
        audioSource.Play();
        // Wait 3 seconds
        yield return new WaitForSeconds(5f);
        
        blackScreenTextO.SetActive(true);
        BlackScreenObject.SetActive(true);
        BlackScreenText.text = "Yes?";

        // Wait another 3 seconds
        yield return new WaitForSeconds(5f);
        PatientText.text = "The patient didn’t show up for their appointment.";
        audioSource.clip = b;
        audioSource.Play();
        StartCoroutine(LerpSpriteListAlpha(colorObjects, 0f, 3f));
        blackScreenTextO.SetActive(false);
        BlackScreenObject.SetActive(false);

        yield return new WaitForSeconds(5f);
        blackScreenTextO.SetActive(true);
        BlackScreenObject.SetActive(true);
        BlackScreenText.text = "Are you sure..? Did they call or leave a message?";
        
        yield return new WaitForSeconds(5f);
        PatientText.text = "No. Nothing.";
        audioSource.clip = c;
        audioSource.Play();
        blackScreenTextO.SetActive(false);
        BlackScreenObject.SetActive(false);
        
        yield return new WaitForSeconds(5f);
        blackScreenTextO.SetActive(true);
        BlackScreenObject.SetActive(true);
        BlackScreenText.text = "…Alright. Thank you.";
        
        Option1.text = "";
        Option2.text = "";
        Option3.text = "";
        
        yield return new WaitForSeconds(5f);
        BlackScreenText.text = "";

        yield return new WaitForSeconds(10f);
        if (Option_chosen == 3)
        {
            SceneManager.LoadScene("Fifth_PathTwo");
        }
        else
        { 
            SceneManager.LoadScene("Fifth_PathOne");
        }
        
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