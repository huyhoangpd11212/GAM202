using UnityEngine;
using UnityEngine.InputSystem;
using Unity.Cinemachine;

public class PlayerCameraSwitcher : MonoBehaviour
{
    public CinemachineCamera firstPerson;
    public CinemachineCamera thirdPerson;

    public InputAction switchAction;

    bool firstView;

    void OnEnable()
    {
        switchAction.Enable();
    }

    void OnDisable()
    {
        switchAction.Disable();
    }

    void Update()
    {
        if (switchAction.triggered)
        {
            firstView = !firstView;

            if (firstView)
            {
                firstPerson.Priority = 20;
                thirdPerson.Priority = 10;
            }
            else
            {
                firstPerson.Priority = 10;
                thirdPerson.Priority = 20;
            }
        }
    }
}