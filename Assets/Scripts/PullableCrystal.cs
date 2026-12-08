using UnityEngine;

[RequireComponent(typeof(Rigidbody))]
public class PullableCrystal : MonoBehaviour
{
    public Rigidbody Body => GetComponent<Rigidbody>();

    public float maxPullSpeed = 5f;
}