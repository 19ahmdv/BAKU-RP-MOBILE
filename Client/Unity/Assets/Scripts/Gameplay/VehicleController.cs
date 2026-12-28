using UnityEngine;

public class VehicleController : MonoBehaviour
{
    public float motorTorque = 1600f;
    public float brakeTorque = 2600f;
    public float steeringAngle = 32f;
    public WheelCollider[] driveWheels;
    public WheelCollider[] steeringWheels;
    private bool occupied;
    private float syncTimer;

    private void Update()
    {
        if (!occupied) return;
        float throttle = Input.GetAxis("Vertical");
        float steering = Input.GetAxis("Horizontal");
        foreach (var wheel in driveWheels) wheel.motorTorque = throttle*motorTorque;
        foreach (var wheel in steeringWheels) wheel.steerAngle = steering*steeringAngle;
        if (Input.GetKey(KeyCode.Space))
            foreach (var wheel in driveWheels) wheel.brakeTorque = brakeTorque;
        else
            foreach (var wheel in driveWheels) wheel.brakeTorque = 0;

        syncTimer -= Time.deltaTime;
        if (syncTimer <= 0)
        {
            // Vehicle sync message uses the server vehicle id supplied by room/session data.
            syncTimer=0.1f;
        }
    }

    public void SetOccupied(bool value) { occupied=value; }
}
