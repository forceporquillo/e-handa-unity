using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.U2D;

public class WaterSpring : MonoBehaviour
{
    private int waveIndex = 0;
    [SerializeField]
    private static SpriteShapeController spriteShapeController = null;
    /////////////////
    [System.NonSerialized]
    public float velocity = 0;
    private float force = 0;
    // current height
    [System.NonSerialized]
    public float height = 0f;
    // normal height
    private float target_height = 0f;
    private float resistance = 40f;
    public void Init(SpriteShapeController ssc)
    {
        var index = transform.GetSiblingIndex();
        waveIndex = index + 1;
        spriteShapeController = ssc;

        velocity = 0;
        height = transform.localPosition.y;
        target_height = transform.localPosition.y;
    }
    public void WaveSpringUpdate(float springStiffness, float dampening)
    {
        height = transform.localPosition.y;
        // maximum extension
        var x = height - target_height;
        var loss = -dampening * velocity;

        force = -springStiffness * x + loss;
        velocity += force;
        var y = transform.localPosition.y;
        transform.localPosition = new Vector3(transform.localPosition.x, y + velocity, transform.localPosition.z);

    }
    public void WavePointUpdate()
    {
        if (spriteShapeController != null)
        {
            Spline waterSpline = spriteShapeController.spline;
            Vector3 wavePosition = waterSpline.GetPosition(waveIndex);
            Debug.Log($"WavePointUpdate | waveIndex: {waveIndex} | oldPos: {wavePosition} | newY: {transform.localPosition.y}");
            waterSpline.SetPosition(waveIndex, new Vector3(wavePosition.x, transform.localPosition.y, wavePosition.z));
        }
    }
    //public void WavePointUpdate()
    //{
    //    if (spriteShapeController == null)
    //        return;

    //    Spline spline = spriteShapeController.spline;

    //    // Guard: waveIndex must be valid
    //    if (waveIndex < 0 || waveIndex >= spline.GetPointCount())
    //        return;

    //    Vector3 current = spline.GetPosition(waveIndex);

    //    float newY = transform.localPosition.y;

    //    // ----- SAFETY FIX -----
    //    // Prevent "point too close" exceptions
    //    float minDistance = 0.05f;   // tweak if needed

    //    // Neighbor before
    //    if (waveIndex - 1 >= 0)
    //    {
    //        Vector3 prev = spline.GetPosition(waveIndex - 1);
    //        if (Mathf.Abs(prev.y - newY) < minDistance)
    //            newY = prev.y + Mathf.Sign(newY - prev.y) * minDistance;
    //    }

    //    // Neighbor after
    //    if (waveIndex + 1 < spline.GetPointCount())
    //    {
    //        Vector3 next = spline.GetPosition(waveIndex + 1);
    //        if (Mathf.Abs(next.y - newY) < minDistance)
    //            newY = next.y + Mathf.Sign(newY - next.y) * minDistance;
    //    }
    //    // ------------------------

    //    Vector3 newPos = new Vector3(current.x, newY, current.z);

    //    // Final write to the spline
    //    spline.SetPosition(waveIndex, newPos);
    //}

    //// Adding a collider so we can detect the falling object
    //// Force send layers set to Nothing
    //// so we the circle springs do not interact with the falling object
    //// we only want to detect when they collide so we can trigger the impact
    //private void OnCollisionEnter2D(Collision2D other) {
    //    if (other.gameObject.tag.Equals("FallingObject")) {
    //        FallingObject fallingObject = other.gameObject.GetComponent<FallingObject>();
    //        Rigidbody2D rb = fallingObject.rigidbody2D;
    //        var speed = rb.linearVelocity;

    //        velocity += speed.y/resistance;
    //    }
    //}
}