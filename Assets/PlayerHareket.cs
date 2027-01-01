using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerHareket : MonoBehaviour
{
    public float hiz = 6.0f;
    public float yercekimi = -9.81f;

    private CharacterController controller;
    private Vector3 dikeyHiz;

    void Start()
    {
        controller = GetComponent<CharacterController>();
    }

    void Update()
    {
        // WASD veya Ok tuşları ile yatay hareket
        float x = Input.GetAxis("Horizontal");
        float z = Input.GetAxis("Vertical");

        Vector3 hareket = transform.right * x + transform.forward * z;
        controller.Move(hareket * hiz * Time.deltaTime);

        // Basit yerçekimi
        if (controller.isGrounded && dikeyHiz.y < 0)
            dikeyHiz.y = -2f;

        dikeyHiz.y += yercekimi * Time.deltaTime;
        controller.Move(dikeyHiz * Time.deltaTime);
    }
}