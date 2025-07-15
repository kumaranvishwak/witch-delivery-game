using UnityEngine;

public class Collectible : MonoBehaviour
{
    private EnvironmentRepeater environmentRepeater;

    private void Start()
    {
        environmentRepeater = FindObjectOfType<EnvironmentRepeater>();
    }

    private void Update()
    {
        if (environmentRepeater != null)
        {
            transform.Translate(Vector3.forward * environmentRepeater.moveSpeed * Time.deltaTime);
        }

        if (transform.position.z < -20f)
        {
            PoolManager.Instance.ReturnToPool(gameObject);
        }
    }
}
