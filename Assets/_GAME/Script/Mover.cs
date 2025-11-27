using UnityEngine;


public class Mover : MonoBehaviour
{
    public Vector3 offset;
    public float speed =1f;
    public bool isMove = false;

    private Vector3 targerPosition;
    private Vector3 originalPosition;

    void Start()
    {
        originalPosition = transform.position;
        targerPosition = transform.position + offset;
    }

    // Update is called once per frame
    void Update()
    {
        if(isMove ==  true)
        {
            transform.position = Vector3.MoveTowards(transform.position, targerPosition, speed * Time.deltaTime);
        }

      
    }
    public void Move()
    {
        targerPosition = originalPosition + offset;
        isMove = true;
    }
    public void Moveback()
    {
        targerPosition = originalPosition;
        isMove = true;
    }
    public void StopMove()
    {
        isMove = false;
    }
    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Vector3 previewPosition = Application.isPlaying ? targerPosition : transform.position + offset;
        Gizmos.DrawSphere(previewPosition, 0.2f);
        Gizmos.DrawLine(transform.position, previewPosition);
    }
}
