using UnityEngine;
using UnityEngine.InputSystem;
public class PlayerCar : MonoBehaviour
{
[serializedfield] private float moveSpeed = 6f;
[serializedfield] private float turnSpeed = 140f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        var keys = keyboards.current;
        if(keys==null) return;

    float drive = 0f;
    float turn = 0f;

    if(keys.wkey.isPressed || keys.upArrowKey.isPressed)
    {
       drive = drive + 1f;
    }
    if(keys.sKey.isPressed || keys.downArrowkey.isPressed)
    {
        drive = drive - 1f;
    }
{}

Transform.Translate(Vector3.up * (drive * moveSpeed * Time.deltaTime));

        {

            {
                
            }

