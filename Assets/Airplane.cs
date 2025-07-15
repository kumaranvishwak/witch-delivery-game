using UnityEngine;
using System;
using System.Collections;
using TMPro;

public class Airplane : MonoBehaviour
{
    public bool active;
    public float thrust = 11f;
    public float booster_thrust = 6f;
    public float turn_rate = 60f;
    public float agility = 6f;
    public float tilt_power = 1f;
    public bool booster_on = false;
    public float velocity;
    public Weapon weapon;
    public UnderTheHood under_the_hood;
    //public Animator animator;

    protected virtual void Start()
    {
        weapon.Init(this);
        under_the_hood = new UnderTheHood(this);
        //animator = GetComponent<Animator>();
    }

    protected virtual void Update()
    {
        if (active)
            under_the_hood.Update();

        //if (thrust == 0 && animator != null)
        //{
        //    animator.Play("StunnedLoop 0");
        //}
        //else
        //{
        //    animator.Play("Idle");
        //}
    }

    public void Adjustthrust(float objthrust) => thrust = objthrust;
    public void Adjusttilt_power(float objtilt_power) => tilt_power = objtilt_power;
    public void Adjustturn_rate(float objturn_rate) => turn_rate = objturn_rate;
    public void Adjustagility(float objagility) => agility = objagility;

    public float GetAxisX() => -under_the_hood.GetAccel().x;
    public float GetAxisY() => under_the_hood.GetAccel().z;

    [Serializable]
    public class Weapon
    {
        Airplane airplane;
        public Transform[] ports;

        public void Init(Airplane airplane)
        {
            this.airplane = airplane;
        }
    }

    [Serializable]
    public class UnderTheHood
    {
        Airplane airplane;
        Transform navigator;
        public Vector3 normal;
        public Vector3 rotation_euler;

        float minX = -10f;
        float maxX = 10f;

        public UnderTheHood(Airplane airplane)
        {
            this.airplane = airplane;
            this.navigator = airplane.transform;
        }

        public void Update()
        {
            // X-axis tilt only (based on device input)
            Vector3 accel = GetAccel();

            // Update position only on X-axis (no forward movement)
            Vector3 pos = navigator.position;
            pos.x += accel.x * Time.deltaTime * 5f; // Adjust speed here if needed
            pos.x = Mathf.Clamp(pos.x, minX, maxX);
            navigator.position = pos;

            // Realistic visual tilting (roll around Z axis only)
            float tiltAmount = Mathf.Clamp(accel.x * 30f, -30f, 30f); // adjust 30f to control max tilt
            Quaternion targetRotation = Quaternion.Euler(0f, 0f, -tiltAmount); // Negative = lean correctly
            navigator.rotation = Quaternion.Slerp(navigator.rotation, targetRotation, airplane.agility * Time.deltaTime);
        }

        public Vector3 GetAccel()
        {
            Vector3 re = Input.acceleration + AirplaneManager.instance.device_default_rotation;

#if UNITY_EDITOR
            re.x = Input.GetAxis("Horizontal");
#endif

            // Remove the minus to match portrait orientation
            re.x = re.x * airplane.tilt_power;

            return new Vector3(re.x, 0f, 0f); // Only X-axis
        }
    }
}
