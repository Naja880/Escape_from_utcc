using UnityEngine;

public class Rotation : MonoBehaviour
{
    public int x = 0;
    public int y = 0;
    public int z = 0;

    // Update is called once per frame
    void Update()
    {
        transform.Rotate(x, y, z);
    }
}
