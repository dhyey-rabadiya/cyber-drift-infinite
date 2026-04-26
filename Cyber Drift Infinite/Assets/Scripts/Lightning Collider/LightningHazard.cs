using UnityEngine;

public class LightningHazard : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        // Only affect the player
        if (!other.transform.root.CompareTag("Player"))
            return;

        // Get the CarHandler and trigger explosion
        CarHandler carHandler = other.transform.root.GetComponent<CarHandler>();

        if (carHandler != null)
            carHandler.ExplodeCar();
    }
}