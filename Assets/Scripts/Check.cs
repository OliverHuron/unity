using UnityEngine;

public class Check : MonoBehaviour
{
    public bool girar;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (girar == true)
            transform.Rotate(0, 3, 0);
    }
}
