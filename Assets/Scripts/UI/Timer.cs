using System.ComponentModel;
using System.Globalization;

using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections;

//Timer that counts down from 60s at beginning of scav section
//
//


public class Timer : MonoBehaviour
{
    //clock sounds
    public AudioSource audioSrc;
    public AudioClip[] tickSounds;

    public float startTime;
    private float timeLeft;

    public CameraController PlayerCam;
    public PlayerMovement Player;
    public DropZone dropZone;
    public GameObject titleScreen;

    private bool gameRunning = false;

    public string JourneyScene;
    public string ScavengingScene;
    public float endDelay;
    public TMP_Text timerText;
    public Button startButton;

    //vars specifically for transition into journey scene - success state
    public CanvasGroup transitionPanel;
    public TMP_Text transitionText;
    public float fadeDuration = 1f;
    public float holdTime = 1.5f;

    private void Awake()
    {
        if (audioSrc == null)
        {
            audioSrc = gameObject.AddComponent<AudioSource>();
        }
    }

    //success; transition to journey scene
    IEnumerator SceneEnd_Success()
    {
        yield return new WaitForSeconds(endDelay);
        //transition to journey scene

        string scavSummary = PersistentInventory.Instance != null ? PersistentInventory.Instance.GetScavSummary() : "nothing";

        transitionText.text = $"You managed to escape with {scavSummary}.";
        transitionPanel.blocksRaycasts = true; //cover the screen

        //fade in to the scene
        float timeElapsed = 0;
        while (timeElapsed < fadeDuration) {
            timeElapsed += Time.deltaTime;
            transitionPanel.alpha = Mathf.Clamp01(timeElapsed / fadeDuration);
            yield return null;
        }

        yield return new WaitForSeconds(holdTime);
        SceneManager.LoadScene(JourneyScene);
    }
 
    //fail state; transition back to game start
    IEnumerator SceneEnd_Fail()
    {
        yield return new WaitForSeconds(endDelay);
        //loop  back to start

        transitionText.text = $"Too slow! The Harbinger left without you...";
        transitionPanel.blocksRaycasts = true; //cover the screen

        //fade in to start
        float timeElapsed = 0;
        while (timeElapsed < fadeDuration)
        {
            timeElapsed += Time.deltaTime;
            transitionPanel.alpha = Mathf.Clamp01(timeElapsed / fadeDuration);
            yield return null;
        }

        yield return new WaitForSeconds(holdTime);
        SceneManager.LoadScene(0);
    }

    void Update()
    {
        if (timeLeft > 0)
        {
            //timer ticks down
            timeLeft -= Time.deltaTime;
            timerText.text = timeLeft.ToString("0.00");        
        }
        else if (gameRunning)
        {
            //timer's done!
            tickingActive = false;
            gameRunning = false;
            startButton.gameObject.SetActive(true);
            timerText.gameObject.SetActive(false);

            PlayerCam.setLookEnabled(false);
            Player.canMove = false;

            //win/fail state
            if (dropZone.PlayerIn)
            {
                dropZone.Deposit(); 
                StartCoroutine(SceneEnd_Success());
            }
            else
            {
                PersistentInventory.Instance.Clear();//you lost; inv clears
                StartCoroutine(SceneEnd_Fail());
                //show game over/retry
            }
        }
    }

    //what do we do when we press play?
    //we let the player move & start the timer countdown
    public void StartClicked()
    {
        titleScreen.SetActive(false);
        tickingActive = true;
        StartCoroutine(TickingTimer()); 

        gameRunning = true;
        timeLeft = startTime;
        startButton.gameObject.SetActive(false);
        timerText.gameObject.SetActive(true);

        PlayerCam.setLookEnabled(true);
        Player.canMove = true;
    }

    //make the tick/tock sounds
    public bool tickingActive = true;
    IEnumerator TickingTimer()
    {
        int x = 0;
        if (tickSounds.Length >= 2)
        {
            while (tickingActive)
            {
                x++;
                if (x % 2 == 0)
                {
                    audioSrc.PlayOneShot(tickSounds[0], 1f); //tick
                }
                else
                {
                    audioSrc.PlayOneShot(tickSounds[1], 1f); //tock
                }
                yield return new WaitForSeconds(.5f);
            }
         }
    }
}
