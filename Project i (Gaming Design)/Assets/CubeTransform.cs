using UnityEngine;

// This script transforms the CubeTran object using Vector3
// It handles Translation, Rotation, and Scaling
public class CubeTransform : MonoBehaviour
{
    // PUBLIC VARIABLES (visible and editable in Unity Inspector) ---

    // Speed at which the cube moves along the X axis
    public float moveSpeed = 2f;

    // Speed at which the cube rotates around the Y axis
    public float rotateSpeed = 90f;

    // Speed at which the cube grows in size
    public float scaleSpeed = 0.5f;

    // Maximum size the cube can grow to (prevents infinite scaling)
    public float maxScale = 3f;

    // UPDATE METHOD
    void Update()
    {
     
        // 1. TRANSLATION: Move the cube along the X axis
        //    Vector3(x, y, z) — we move only on X, so Y and Z are 0
        //    Time.deltaTime makes the speed the same on all computers
       
        transform.Translate(new Vector3(moveSpeed, 0, 0) * Time.deltaTime);

        // Reset position if cube moves too far (so it loops back)
        if (transform.position.x > 10f)
        {
            transform.position = new Vector3(-10f, transform.position.y, transform.position.z);
        }

        // 2. ROTATION: Spin the cube around the Y axis
        //    Vector3(x, y, z) — rotating on Y axis only
        //    Time.deltaTime keeps rotation smooth and frame-rate independent
  
        transform.Rotate(new Vector3(0, rotateSpeed, 0) * Time.deltaTime);

      
        // 3. SCALING: Gradually increase the cube's size
        //    We check if current size is below maxScale before growing
        //    Vector3(x, y, z) — all 3 axes scale equally for uniform growth
    
        if (transform.localScale.x < maxScale)
        {
            transform.localScale += new Vector3(scaleSpeed, scaleSpeed, scaleSpeed) * Time.deltaTime;
        }
    }
}