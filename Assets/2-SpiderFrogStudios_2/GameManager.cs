using TMPro;
using UnityEngine;
using UnityEngine.UI;
using System.Collections;

namespace SpiderFrogStudios_2
{
    public class GameManager : MonoBehaviour
    {
        [SerializeField] private Image cheeseImage;
        [SerializeField] private Image cheeseGraterNoCheese;
        [SerializeField] private Image cheeseGraterCheese;
        [SerializeField] private Image ratHand;
        [SerializeField] private Image winningEndScreen;
        [SerializeField] private Animator WKeyAnimator;
        [SerializeField] private Animator SKeyAnimator;
        [SerializeField] private Animator WKeyPressedAnimator;
        [SerializeField] private Animator SKeyPressedAnimator;
        [SerializeField] private ParticleSystem cheeseParticles;
        [SerializeField] private AudioClip winSound;
        [SerializeField] private AudioClip backgroundTrack;
        [SerializeField] private AudioClip grateAndScreams;
        [SerializeField] private AudioClip grateClip;
        [SerializeField] private Image cheesePlate;
        private float cheeseFillAmount = 1f;
        public AnimationCurve GrateCountNeeded;
        private int grateCount;
        private float grateFillSubtraction;
        private bool isLastKeyW;
        private bool isFirstKeyPressed = false;
        private float cheeseGraterCheeseOp = 0f;
        private float cheeseGraterNoCheeseOp = 1f;
        private AudioSource audioSource;
        private AudioSource grateSource;
        private AudioSource screamSource;
        private double grateStopTime;
        private bool grateWindowOpen;

        IEnumerator Start()
        {
            SetOpacity(winningEndScreen, 0f);
            SetOpacity(cheesePlate, 0f);
            WKeyAnimator.Play("WKeyAnimator", 0, 0f);
            SKeyAnimator.Play("SKeyAnimator", 0, 0f);
            cheeseImage.type = Image.Type.Filled;
            cheeseImage.fillMethod = Image.FillMethod.Horizontal;
            cheeseImage.fillOrigin = (int)Image.OriginHorizontal.Left;
            cheeseImage.fillAmount = 1f;
            float difficulty = Managers.MinigamesManager.GetCurrentMinigameDifficulty();
            grateCount = Mathf.CeilToInt(GrateCountNeeded.Evaluate(difficulty));
            grateFillSubtraction = 1f / grateCount;
            audioSource = Managers.AudioManager.CreateAudioSource();
            if (grateAndScreams != null)
            {
                screamSource = Managers.AudioManager.CreateAudioSource();
                if (screamSource != null)
                {
                    screamSource.clip = grateAndScreams;
                    screamSource.volume = 0f;
                    screamSource.Play();
                }
            }

            if (grateClip != null)
            {
                grateSource = Managers.AudioManager.CreateAudioSource();
                if (grateSource != null)
                {
                    grateSource.clip = grateClip;
                    grateSource.loop = true;
                }
            }
            
            yield return new WaitForSeconds(0.2f);

            WKeyAnimator.Play("WKey", 0, 0f);
            SKeyAnimator.Play("SKey", 0, 0f);
            if (audioSource != null && backgroundTrack != null)
                audioSource.PlayOneShot(backgroundTrack);
        }

        void Update()
        {
            if (cheeseFillAmount <= 0)
            {
                if (audioSource != null && winSound != null)
                {
                    audioSource.PlayOneShot(winSound);
                }

                if (cheeseParticles != null)
                    cheeseParticles.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);

                SetOpacity(winningEndScreen, 1f);
                Managers.MinigamesManager.DeclareCurrentMinigameWon();
                Managers.MinigamesManager.EndCurrentMinigame(3f);
                this.enabled = false;
                return;
            }

            if (!isFirstKeyPressed)
            {
                if (Input.GetKeyDown(KeyCode.W))
                {
                    WKeyPressedAnimator.Play("WKeyPressed", 0, 0f);
                    isFirstKeyPressed = true;
                    isLastKeyW = true;
                    ratHand.rectTransform.localRotation = Quaternion.Euler(0f, 0f, isLastKeyW ? 10f : -10f);
                    cheeseFillAmount -= grateFillSubtraction;
                    SetHorizontalCrop(cheeseFillAmount);
                    cheeseGraterCheeseOp += grateFillSubtraction;
                    SetOpacity(cheesePlate, cheeseGraterCheeseOp);
                    cheeseGraterNoCheeseOp -= grateFillSubtraction;
                    SetOpacity(cheeseGraterNoCheese, cheeseGraterNoCheeseOp);
                    PlayGrateEffects();
                }
                
                if (Input.GetKeyDown(KeyCode.S))
                {
                    SKeyPressedAnimator.Play("SKeyPressed", 0, 0f);
                    isFirstKeyPressed = true;
                    isLastKeyW = false;
                    ratHand.rectTransform.localRotation = Quaternion.Euler(0f, 0f, isLastKeyW ? 10f : -10f);
                    cheeseFillAmount -= grateFillSubtraction;
                    SetHorizontalCrop(cheeseFillAmount);
                    cheeseGraterCheeseOp += grateFillSubtraction;
                    SetOpacity(cheesePlate, cheeseGraterCheeseOp);
                    cheeseGraterNoCheeseOp -= grateFillSubtraction;
                    SetOpacity(cheeseGraterNoCheese, cheeseGraterNoCheeseOp);
                    PlayGrateEffects();
                }
            }
            
            if (Input.GetKeyDown(KeyCode.W))
            {
                if (!isLastKeyW)
                {
                    WKeyPressedAnimator.Play("WKeyPressed", 0, 0f);
                    cheeseFillAmount -= grateFillSubtraction;
                    SetHorizontalCrop(cheeseFillAmount);
                    isLastKeyW = true;
                    ratHand.rectTransform.localRotation = Quaternion.Euler(0f, 0f, isLastKeyW ? 10f : -10f);
                    cheeseGraterCheeseOp += grateFillSubtraction;
                    SetOpacity(cheesePlate, cheeseGraterCheeseOp);
                    cheeseGraterNoCheeseOp -= grateFillSubtraction;
                    SetOpacity(cheeseGraterNoCheese, cheeseGraterNoCheeseOp);
                    PlayGrateEffects();
                }
            }

            if (Input.GetKeyDown(KeyCode.S))
            {
                if (isLastKeyW)
                {
                    SKeyPressedAnimator.Play("SKeyPressed", 0, 0f);
                    cheeseFillAmount -= grateFillSubtraction;
                    SetHorizontalCrop(cheeseFillAmount);
                    isLastKeyW = false;
                    ratHand.rectTransform.localRotation = Quaternion.Euler(0f, 0f, isLastKeyW ? 10f : -10f);
                    cheeseGraterCheeseOp += grateFillSubtraction;
                    SetOpacity(cheesePlate, cheeseGraterCheeseOp);
                    cheeseGraterNoCheeseOp -= grateFillSubtraction;
                    SetOpacity(cheeseGraterNoCheese, cheeseGraterNoCheeseOp);
                    PlayGrateEffects();
                }
            }

        }

        public void SetHorizontalCrop(float visibleRatio)
        {
            cheeseImage.fillAmount = Mathf.Clamp01(visibleRatio);
        }
        
        public void SetOpacity(Image image, float opacity)
        {
            Color color = image.color;
            color.a = Mathf.Clamp01(opacity);
            image.color = color;
        }
        
        private void PlayGrateEffects()
        {
            ExplodeCheese();
            grateStopTime = AudioSettings.dspTime + 0.3;
            if (screamSource != null)
                screamSource.volume = Mathf.Clamp01(cheeseGraterNoCheeseOp);

            if (grateWindowOpen)
                return;

            grateWindowOpen = true;
            if (grateSource != null)
                grateSource.Play();
            StartCoroutine(StopGratingAfterInput());
        }

        private IEnumerator StopGratingAfterInput()
        {
            while (AudioSettings.dspTime < grateStopTime)
                yield return null;

            // Silence the scream without resetting its playback position.
            if (screamSource != null)
                screamSource.volume = 0f;
            if (grateSource != null)
                grateSource.Stop();
            grateWindowOpen = false;
        }

        private void OnDestroy()
        {
            if (screamSource != null)
                screamSource.Stop();
            if (grateSource != null)
                grateSource.Stop();
        }

        public void ExplodeCheese()
        {
            for (int i = 0; i < 3; i++)
            {
                var particle = new ParticleSystem.EmitParams();

                particle.position = cheeseParticles.transform.position
                                    + new Vector3(0f, Random.Range(-1.5f, 1.5f), 0f);

                particle.velocity = new Vector3(
                    Random.Range(1f, 3f),
                    Random.Range(-2f, -0.5f),
                    0f
                );

                particle.rotation = Random.Range(0f, 360f);

                cheeseParticles.Emit(particle, 1);
            }
        }
    }
}
