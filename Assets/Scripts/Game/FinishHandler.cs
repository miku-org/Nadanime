using UnityEngine;

public class FinishHandler : MonoBehaviour
{
    private bool isFinished = false;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter(Collider other)
    {
        if (isFinished)
            return;

        if (other.CompareTag("Player"))
        {
            isFinished = true;
            SoundEffects.PlayFinish();

            GameManager.instance.FinishLevel();
        }
    }
}
