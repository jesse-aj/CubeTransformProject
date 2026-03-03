# CubeTransformProject

A Unity 3D project demonstrating object transformation using the **Vector3** data type and **C# scripting**. The project covers Translation, Rotation, and Scaling applied to a 3D Cube object through the Unity Transform component.

---

## Project Overview

| Property | Value |
|---|---|
| Engine | Unity 3D |
| Language | C# |
| Template | 3D Core |
| Scene Object | CubeTran (Cube) |
| Script | CubeTransform.cs |
| Transformations | Translation, Rotation, Scaling |

---

## Getting Started

### Prerequisites
- Unity Hub installed
- Unity Editor (2021.3 LTS or later recommended)
- Visual Studio (installed alongside Unity)

### Setup Steps
1. Open Unity Hub and click **New project**
2. Select the **3D** template
3. Name the project `CubeTransformProject` and click **Create**
4. In the **Hierarchy** panel: right-click → **3D Object** → **Cube**
5. Rename the Cube to `CubeTran`
6. In the **Project** panel: right-click → **Create** → **C# Script** → name it `CubeTransform`
7. Double-click the script to open Visual Studio, paste in the code, and save
8. Drag the `CubeTransform` script onto the `CubeTran` object in the Inspector
9. Press the **▶ Play** button to run the scene

---

## Project Structure
```
CubeTransformProject/
    Assets/
        Scenes/
            SampleScene.unity       ← Main scene file
        Scripts/
            CubeTransform.cs        ← Main C# script
    ProjectSettings/
    Packages/
    README.md
```

---

## How It Works

The `CubeTransform.cs` script is attached to `CubeTran` and runs three transformations every frame inside Unity's `Update()` method.

### 1. Translation (Movement)
Moves the cube continuously along the **X axis**. Resets to X = -10 when it goes beyond X = 10, creating a loop.
```csharp
transform.Translate(new Vector3(moveSpeed, 0, 0) * Time.deltaTime);
```

### 2. Rotation (Spinning)
Spins the cube continuously around the **Y axis**.
```csharp
transform.Rotate(new Vector3(0, rotateSpeed, 0) * Time.deltaTime);
```

### 3. Scaling (Growing)
Gradually grows the cube on all axes until it reaches `maxScale`.
```csharp
transform.localScale += new Vector3(scaleSpeed, scaleSpeed, scaleSpeed) * Time.deltaTime;
```

---

## Inspector Variables

All variables are `public` and editable directly from the Unity Inspector:

| Variable | Default | Description |
|---|---|---|
| `moveSpeed` | `2f` | Speed of movement along the X axis |
| `rotateSpeed` | `90f` | Degrees per second for Y axis rotation |
| `scaleSpeed` | `0.5f` | Rate at which the cube grows each second |
| `maxScale` | `3f` | Maximum size the cube will grow to |

---

## The Script
```csharp
using UnityEngine;

// This script transforms the CubeTran object using Vector3
// It handles Translation, Rotation, and Scaling
public class CubeTransform : MonoBehaviour
{
    // PUBLIC VARIABLES - editable in the Unity Inspector
    public float moveSpeed = 2f;       // Speed of movement along X axis
    public float rotateSpeed = 90f;    // Degrees per second of rotation
    public float scaleSpeed = 0.5f;    // Rate of size increase per second
    public float maxScale = 3f;        // Maximum size limit

    void Update()
    {
        // 1. TRANSLATION: Move the cube along the X axis
        transform.Translate(new Vector3(moveSpeed, 0, 0) * Time.deltaTime);

        // Reset position when cube moves too far right
        if (transform.position.x > 10f)
            transform.position = new Vector3(-10f, transform.position.y, transform.position.z);

        // 2. ROTATION: Spin the cube around the Y axis
        transform.Rotate(new Vector3(0, rotateSpeed, 0) * Time.deltaTime);

        // 3. SCALING: Grow the cube until it reaches maxScale
        if (transform.localScale.x < maxScale)
            transform.localScale += new Vector3(scaleSpeed, scaleSpeed, scaleSpeed) * Time.deltaTime;
    }
}
```

---

## Key Concepts Used

| Concept | Purpose |
|---|---|
| `Vector3` | Represents 3D coordinates (X, Y, Z) for direction and magnitude |
| `transform.Translate()` | Moves the object relative to its current position |
| `transform.Rotate()` | Rotates the object around a given axis |
| `transform.localScale` | Controls the size of the object in the scene |
| `Update()` | Unity's built-in method called once per frame |
| `Time.deltaTime` | Makes transformations frame-rate independent |
| `public` variables | Exposes values to the Unity Inspector for easy editing |

---

## Expected Outcome

When Play is pressed in Unity:
- The cube **moves** smoothly from left to right and loops back
- The cube **rotates** continuously around its Y axis
- The cube **grows** gradually until it reaches the max scale limit
- All motion is smooth due to `Time.deltaTime`

---

## Deliverables

1. Project uploaded to GitHub via Unity Git
2. Project logged in student logbook
3. Coloured screenshot of final output printed
4. Completed project on personal laptop

---

## Course Information

| Field | Details |
|---|---|
| Course | Game Design and Programming |
| Project | Project 1 - Unity 3D Vector3 Transformation |
| Engine | Unity 3D (2021.3 LTS or later) |
| Language | C# |
