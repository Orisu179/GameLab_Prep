using UnityEngine;
using Unity.Cinemachine;

public class CamShake : MonoBehaviour
{
    
    [SerializeField] private CinemachineImpulseSource _impulseSource;
    [SerializeField] private float _powerAmount;
    [SerializeField] private float shakeForce = 1f;


    public void TriggerScreenShake()
    {
        _impulseSource.GenerateImpulse(shakeForce);
    }


}
