using UnityEngine;

public class DiamondCollectible : MonoBehaviour
{
    [SerializeField]
    AudioClip collectSound;

    private void OnTriggerEnter(Collider other)
    {
        if (!other.transform.root.CompareTag("Player"))
            return;

        DiamondManager.Instance.AddDiamond();

        AudioSource.PlayClipAtPoint(collectSound, transform.position);

        gameObject.SetActive(false);
    }
}