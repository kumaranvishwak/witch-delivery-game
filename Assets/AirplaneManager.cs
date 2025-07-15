using UnityEngine;
using System;

public class AirplaneManager : MonoBehaviour
{
    public static AirplaneManager instance;
    public Airplane airplane;
    public Vector3 device_default_rotation;
    public CameraControl camera_control;

    void Awake()
    {
        instance = this;
        // Optional: Reset on start
        ResetDeviceDefaultRotation();
    }

    void Update()
    {
        camera_control.Update();
    }

    public void StartCameraControl()
    {
        camera_control.active = true;
    }

    public void StopCameraControl()
    {
        camera_control.active = false;
    }

    public void StartAirplaneControl()
    {
        airplane.active = true;
    }

    public void StopAirplaneControl()
    {
        airplane.active = false;
    }

    public void ResetDeviceDefaultRotation()
    {
        device_default_rotation = Vector3.zero - Input.acceleration;
    }

    [Serializable]
    public class CameraControl
    {
        public bool active;
        public Transform camera;
        public Transform target_to_follow;
        public Transform target_to_lookat;
        public float follow_smoothness = 3.33f;
        public float lookat_smoothness = 3.33f;

        public void Update()
        {
            if (active)
            {
                // Follow only X position
                Vector3 desiredPos = new Vector3(target_to_follow.position.x, camera.position.y, camera.position.z);
                camera.position = Vector3.Lerp(camera.position, desiredPos, follow_smoothness * Time.deltaTime);

                // Look at target
                Quaternion targetRotation = Quaternion.LookRotation(target_to_lookat.position - camera.position);
                Vector3 euler = Quaternion.Slerp(camera.rotation, targetRotation, lookat_smoothness * Time.deltaTime).eulerAngles;

                // Lock X rotation to 20 degrees
                euler.x = 20f;

                // Apply the adjusted rotation
                camera.rotation = Quaternion.Euler(euler);
            }
        }
    }
}
