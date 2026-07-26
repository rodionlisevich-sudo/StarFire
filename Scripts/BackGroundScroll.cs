using UnityEngine;

public class BackgroundScroll : MonoBehaviour
{
    //[SerializeField]
    private Transform back_transform;
    private float back_Size;
    private float back_Pos;
    public float speed = 5f;

    private void Start()
    {
        back_transform = GetComponent<Transform>();
        back_Size = GetComponent<SpriteRenderer>().bounds.size.y;
    }

    private void FixedUpdate()
    {
        back_Pos += speed * Time.deltaTime;
        back_Pos = Mathf.Repeat(back_Pos, back_Size);
        back_transform.position = new Vector3(0, back_Pos, 0);
    }
}
