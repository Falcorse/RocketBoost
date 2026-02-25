using UnityEngine;
using UnityEngine.InputSystem;

public class Movement : MonoBehaviour
{
    [SerializeField] InputAction thrust;
    [SerializeField] InputAction rotation;
    [SerializeField] float ThrustStrength =1000f;
    [SerializeField] float RotationStrength =10f;
    [SerializeField] AudioClip mainEngine;
    [SerializeField] ParticleSystem MainBooster;
    [SerializeField] ParticleSystem LeftBooster;
    [SerializeField] ParticleSystem RightBooster;
    Rigidbody rb;
    AudioSource audioSource;

    private void OnEnable()
    {
        thrust.Enable();
        rotation.Enable();
    }
    private void Start()
    {
        rb = GetComponent<Rigidbody>();
        audioSource = GetComponent<AudioSource>();
    }
    void FixedUpdate()
    {
        ProcessThrust();
        ProcessRotation();
    }
    void ProcessThrust()
    {
        if (thrust.IsPressed())
        {
            rb.AddRelativeForce((Vector3.up * ThrustStrength) * Time.fixedDeltaTime);
            if (!audioSource.isPlaying)
            {
                audioSource.PlayOneShot(mainEngine);
            }

            MainBooster.Play();
        }
        else
        {
            audioSource.Stop();
            MainBooster.Stop();
        }
    }
    void ProcessRotation()
    {
        float RotationInput = rotation.ReadValue<float>();
        if(RotationInput < 0)
        {
            ApplyRotation(RotationStrength);
            RightBooster.Play();
        }
        else if(RotationInput > 0)
        {
            ApplyRotation(-RotationStrength);
            LeftBooster.Play();

        }

    }
    void ApplyRotation(float RotateThisFrame)
    {
        rb.freezeRotation = true;
        transform.Rotate((Vector3.forward *RotateThisFrame) * Time.fixedDeltaTime);
        rb.freezeRotation = false;
    }

}
