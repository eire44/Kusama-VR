using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(CharacterController))]
public class Mov_Controller : MonoBehaviour
{
    [Header("Movimiento continuo VR")]
    [SerializeField] float moveSpeed = 5f;
    [SerializeField] float gravity = -9.81f; 
    [SerializeField] float sprintSpeed = 5.0f;


    [Header("Referencias VR")]
    [SerializeField] Transform cameraTransform;
    [SerializeField] InputActionProperty moveAction;   // Thumbstick izquierdo (Vector2)
    //[SerializeField] InputActionProperty sprintAction; // Botón/trigger opcional para ir más rápido


    [Header("Respawn")]
    [SerializeField] bool useFallLimit = false;
    [SerializeField] float fallLimit = -10f;


    Vector3 velocity;
    CharacterController controller;
    Vector3 startPosition;

    void OnEnable()
    {
        moveAction.action?.Enable();
        //sprintAction.action?.Enable();
    }

    void OnDisable()
    {
        moveAction.action?.Disable();
        //sprintAction.action?.Disable();
    }

    void Start()
    {
        startPosition = transform.position;
        controller = GetComponent<CharacterController>();

        if (cameraTransform == null && Camera.main != null)
            cameraTransform = Camera.main.transform;
    }

    void Update()
    {
        if (useFallLimit && transform.position.y < fallLimit)
        {
            Respawn();
            return;
        }

        Move();
    }

    void Move()
    {
        Vector2 input = moveAction.action != null
            ? moveAction.action.ReadValue<Vector2>()
            : Vector2.zero;

        //bool isSprinting = sprintAction.action != null && sprintAction.action.IsPressed();
        //float currentSpeed = isSprinting ? sprintSpeed : moveSpeed;

        // Tomamos la dirección hacia adelante y a la derecha según hacia dónde mira la cabeza,
        // pero aplanada en el eje Y para no volar ni hundirnos al mirar arriba/abajo.
        Vector3 forward = cameraTransform != null ? cameraTransform.forward : transform.forward;
        Vector3 right = cameraTransform != null ? cameraTransform.right : transform.right;

        forward.y = 0f;
        right.y = 0f;
        forward.Normalize();
        right.Normalize();

        Vector3 moveDirection = (right * input.x + forward * input.y);
        if (moveDirection.sqrMagnitude > 1f)
            moveDirection.Normalize();

        controller.Move(moveDirection * moveSpeed * Time.deltaTime);

        if (controller.isGrounded && velocity.y < 0f)
            velocity.y = -2f;

        velocity.y += gravity * Time.deltaTime;
        controller.Move(velocity * Time.deltaTime);
    }

    void Respawn()
    {
        if (controller != null)
            controller.enabled = false;

        transform.position = startPosition; 
        velocity = Vector3.zero;

        if (controller != null)
            controller.enabled = true;
    }
}
    