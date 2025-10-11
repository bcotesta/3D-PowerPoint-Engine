using UnityEngine;
using System.Collections.Generic;

public class Slide : MonoBehaviour
{
    [SerializeField] private Vector3 slideCameraPosition;
    [SerializeField] private Vector3 slideCameraRotation;       // Euler angles
    [SerializeField] private List<GameObject> slideObjects;
}
