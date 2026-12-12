using UnityEngine;

public class ScrollingBackground : MonoBehaviour
{
    //backgrounds
    public Transform background1;
    public Transform background2;

    //scroll speed
    public float scrollSpeed = 1f;

    private float backgroundHeight;

    void Start()
    {
        if (background1 == null || background2 == null) return;

        //get background height
        SpriteRenderer sr = background1.GetComponent<SpriteRenderer>();
        backgroundHeight = sr.bounds.size.y;

        //place second background above first
        background2.position = background1.position + Vector3.up * backgroundHeight;
    }

    void Update()
    {
        if (background1 == null || background2 == null || backgroundHeight <= 0f) return;

        //move backgrounds
        Vector3 movement = Vector3.down * scrollSpeed * Time.deltaTime;

        background1.position += movement;
        background2.position += movement;

        //loop backgrounds
        if (background1.position.y <= -backgroundHeight)
        {
            background1.position = background2.position + Vector3.up * backgroundHeight;
        }

        if (background2.position.y <= -backgroundHeight)
        {
            background2.position = background1.position + Vector3.up * backgroundHeight;
        }
    }
}