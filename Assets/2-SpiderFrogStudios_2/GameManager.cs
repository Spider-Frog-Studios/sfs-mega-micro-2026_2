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
        [SerializeField] private Animator WKeyAnimator;
        [SerializeField] private Animator SKeyAnimator;
        [SerializeField] private Animator WKeyPressedAnimator;
        [SerializeField] private Animator SKeyPressedAnimator;
        [SerializeField] private ParticleSystem cheeseParticles;
        [SerializeField] private AudioClip winSound;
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

        IEnumerator Start()
        {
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
            
            yield return new WaitForSeconds(0.2f);

            WKeyAnimator.Play("WKey", 0, 0f);
            SKeyAnimator.Play("SKey", 0, 0f);
        }

        void Update()
        {
            if (cheeseFillAmount <= 0)
            {
                if (audioSource != null && winSound != null)
                {
                    audioSource.PlayOneShot(winSound);
                }

                Managers.MinigamesManager.DeclareCurrentMinigameWon();
                Managers.MinigamesManager.EndCurrentMinigame(1f);
                this.enabled = false;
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
                    ExplodeCheese();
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
                    ExplodeCheese();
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
                    ExplodeCheese();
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
                    ExplodeCheese();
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
